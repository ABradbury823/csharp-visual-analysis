using Analyzer.Models;

namespace Analyzer.Analyzers.Relationships.Extractors;

/// <summary>
/// Extracts relationships from a specific type of element (class, struct, or interface).
/// </summary>
public interface IRelationshipExtractor<in TTypeData> where TTypeData : TypeData
{
    /// <summary>
    /// Extracts relationships from the specified type data.
    /// </summary>
    /// <param name="typeData">The type to extract relationships from.</param>
    /// <param name="typeLookup">Dictionary of all known types for resolving references.</param>
    /// <param name="existingRelationships">Existing relationships to avoid duplicates.</param>
    /// <returns>A list of relationships found in this type.</returns>
    List<RelationshipData> ExtractRelationships(
        TTypeData typeData,
        Dictionary<string, TypeData> typeLookup,
        HashSet<(string Source, string Target)> existingRelationships);
}