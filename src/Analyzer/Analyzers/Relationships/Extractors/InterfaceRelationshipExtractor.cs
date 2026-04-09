using Analyzer.Models;

namespace Analyzer.Analyzers.Relationships.Extractors;

/// <summary>
/// Extracts interface inheritance and member type dependencies from interfaces.
/// </summary>
public class InterfaceRelationshipExtractor(ITypeNameResolver typeNameResolver) 
    : RelationshipExtractorBase<InterfaceData>(typeNameResolver)
{
    /// <summary>
    /// Extracts relationships based on the base types of the interface, which represent inherited interfaces.
    /// </summary>
    /// <param name="interfaceData">The interface data for which to extract relationships.</param>
    /// <param name="typeLookup">A lookup dictionary for resolving type names.</param>
    /// <returns>A list of extracted relationship data.</returns>
    protected override List<RelationshipData> ExtractBaseTypeRelationships(
        InterfaceData interfaceData,
        Dictionary<string, TypeData> typeLookup)
    {
        var relationships = new List<RelationshipData>();

        foreach (var baseType in interfaceData.BaseTypes)
        {
            var resolvedType = ResolveType(baseType, typeLookup);
            if (resolvedType == null)
                continue;

            relationships.Add(new RelationshipData
            {
                Source = interfaceData.FullyQualifiedName,
                Target = resolvedType,
                Type = RelationshipType.Inheritance
            });
        }

        return relationships;
    }

    /// <summary>
    /// Returns the set of type names that are referenced by the interface's members (properties and methods).
    /// </summary>
    /// <param name="interfaceData">The interface data for which to extract referenced type names.</param>
    /// <returns>A collection of referenced type names.</returns>
    protected override IEnumerable<string> GetReferencedTypeNames(InterfaceData interfaceData)
    {
        return TypeReferenceCollector.CollectFromInterfaceMembers(
            interfaceData.Properties,
            interfaceData.Methods);
    }
}