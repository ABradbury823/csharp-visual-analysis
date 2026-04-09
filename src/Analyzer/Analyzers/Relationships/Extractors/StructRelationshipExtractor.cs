using Analyzer.Models;

namespace Analyzer.Analyzers.Relationships.Extractors;

/// <summary>
/// Extracts interface implementation and member type dependencies from structs.
/// </summary>
public class StructRelationshipExtractor(ITypeNameResolver typeNameResolver) 
    : RelationshipExtractorBase<StructData>(typeNameResolver)
{
    /// <summary>
    /// Extracts relationships based on the base types of the struct, which represent implemented interfaces.
    /// </summary>
    /// <param name="typeData">The struct data for which to extract relationships.</param>
    /// <param name="typeLookup">A lookup dictionary for resolving type names.</param>
    /// <returns>A list of extracted relationship data.</returns>
    protected override List<RelationshipData> ExtractBaseTypeRelationships(
        StructData typeData,
        Dictionary<string, TypeData> typeLookup)
    {
        var relationships = new List<RelationshipData>();

        foreach (var baseType in typeData.BaseTypes)
        {
            var resolvedType = ResolveType(baseType, typeLookup);
            if (resolvedType == null)
                continue;

            relationships.Add(new RelationshipData
            {
                Source = typeData.FullyQualifiedName,
                Target = resolvedType,
                Type = RelationshipType.Implementation
            });
        }

        return relationships;
    }

    /// <summary>
    /// Returns the set of type names that are referenced by the struct's members (fields, properties, and methods).
    /// </summary>
    /// <param name="typeData">The struct data for which to extract referenced type names.</param>
    /// <returns>A collection of referenced type names.</returns>
    protected override IEnumerable<string> GetReferencedTypeNames(StructData typeData)
    {
        return TypeReferenceCollector.CollectFromMembers(
            typeData.Fields,
            typeData.Properties,
            typeData.Methods);
    }
}