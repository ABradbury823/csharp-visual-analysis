using Analyzer.Models;

namespace Analyzer.Analyzers.Relationships.Extractors;

public abstract class RelationshipExtractorBase<TTypeData>(
    ITypeNameResolver typeNameResolver) : IRelationshipExtractor<TTypeData>
    where TTypeData : TypeData
{
    private readonly ITypeNameResolver _typeNameResolver = typeNameResolver;

    /// <summary>
    /// Extracts relationships for the given type data, including base type relationships and dependency relationships.
    /// </summary>
    /// <param name="typeData">The type data for which to extract relationships.</param>
    /// <param name="typeLookup">A lookup dictionary for resolving type names.</param>
    /// <param name="existingRelationships">A set of existing relationships to avoid duplicates.</param>
    /// <returns>A list of extracted relationship data.</returns>
    public List<RelationshipData> ExtractRelationships(
        TTypeData typeData,
        Dictionary<string, TypeData> typeLookup,
        HashSet<(string Source, string Target)> existingRelationships)
    {
        var relationships = new List<RelationshipData>();

        relationships.AddRange(ExtractBaseTypeRelationships(typeData, typeLookup));
        relationships.AddRange(ExtractDependencyRelationships(typeData, typeLookup, existingRelationships));

        return relationships;
    }

    protected abstract List<RelationshipData> ExtractBaseTypeRelationships(
        TTypeData typeData,
        Dictionary<string, TypeData> typeLookup);

    protected abstract IEnumerable<string> GetReferencedTypeNames(TTypeData typeData);

    /// <summary>
    /// Extracts dependency relationships for the given type data by analyzing its referenced types. 
    /// It resolves each referenced type against the provided type lookup table and creates a dependency relationship if the resolved type is valid and not already recorded in existing relationships.
    /// </summary>
    /// <param name="typeData">The type data for which to extract dependency relationships.</param>
    /// <param name="typeLookup">A lookup dictionary for resolving type names.</param>
    /// <param name="existingRelationships">A set of existing relationships to avoid duplicates.</param>
    /// <returns>A list of extracted dependency relationship data.</returns>
    private List<RelationshipData> ExtractDependencyRelationships(
        TTypeData typeData,
        Dictionary<string, TypeData> typeLookup,
        HashSet<(string Source, string Target)> existingRelationships)
    {
        var source = typeData.FullyQualifiedName;
        var dependencies = new List<RelationshipData>();

        var referencedTypeNames = GetReferencedTypeNames(typeData);

        foreach (var referencedType in referencedTypeNames)
        {
            var typeNames = _typeNameResolver.ExtractTypesFromGeneric(referencedType);

            foreach (var typeName in typeNames)
            {
                var resolvedType = _typeNameResolver.ResolveTypeName(typeName, typeLookup);

                if (resolvedType == null || resolvedType == source)
                    continue; // Skip if the type cannot be resolved or if it references itself

                if (existingRelationships.Contains((source, resolvedType)))
                    continue; // Skip if this relationship has already been recorded

                dependencies.Add(new RelationshipData
                {
                    Source = source,
                    Target = resolvedType,
                    Type = RelationshipType.Dependency
                });

                existingRelationships.Add((source, resolvedType));
            }
        }

        return dependencies;
    }

    /// <summary>
    /// Resolves a type name to its fully qualified name using the provided type lookup table. 
    /// </summary>
    /// <param name="typeName">The name of the type to resolve.</param>
    /// <param name="typeLookup">A lookup dictionary for resolving type names.</param>
    /// <returns>The fully qualified name of the type, or null if it cannot be resolved.</returns>
    protected string? ResolveType(string typeName, Dictionary<string, TypeData> typeLookup)
    {
        return _typeNameResolver.ResolveTypeName(typeName, typeLookup);
    }
}