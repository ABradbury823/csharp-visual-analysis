using Analyzer.Models;

namespace Analyzer.Analyzers.Relationships.Extractors;

/// <summary>
/// Extracts inheritance and implementation relationships from classes.
/// </summary>
public class ClassRelationshipExtractor(ITypeNameResolver typeNameResolver) 
    : RelationshipExtractorBase<ClassData>(typeNameResolver)
{
    /// <summary>
    /// Extracts relationships based on the base types of the class, which represent implemented interfaces or inherited classes.
    /// </summary>
    /// <param name="classData">The class data for which to extract relationships.</param>
    /// <param name="typeLookup">A lookup dictionary for resolving type names.</param>
    /// <returns>A list of extracted relationship data.</returns>
    protected override List<RelationshipData> ExtractBaseTypeRelationships(
        ClassData classData,
        Dictionary<string, TypeData> typeLookup)
    {
        var relationships = new List<RelationshipData>();

        foreach (var baseType in classData.BaseTypes)
        {
            var resolvedType = ResolveType(baseType, typeLookup);
            if (resolvedType == null)
                continue;

            // note: assumes that typeLookup is populated with all relevant types
            var relationshipType = typeLookup[resolvedType] is InterfaceData
                ? RelationshipType.Implementation
                : RelationshipType.Inheritance;

            relationships.Add(new RelationshipData
            {
                Source = classData.FullyQualifiedName,
                Target = resolvedType,
                Type = relationshipType
            });
        }

        return relationships;
    }

    /// <summary>
    /// Returns the set of type names that are referenced by the class's members (fields, properties, and methods).
    /// </summary>
    /// <param name="classData">The class data for which to extract referenced type names.</param>
    /// <returns>A collection of referenced type names.</returns>
    protected override IEnumerable<string> GetReferencedTypeNames(ClassData classData)
    {
        return TypeReferenceCollector.CollectFromMembers(
            classData.Fields,
            classData.Properties,
            classData.Methods);
    }
}