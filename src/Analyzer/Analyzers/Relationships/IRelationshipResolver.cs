using Analyzer.Models;

namespace Analyzer.Analyzers.Relationships;

/// <summary>
/// Resolves relationships between types found in an analysis result,
/// classifying inheritance, implementation, and dependency connections.
/// </summary>
public interface IRelationshipResolver
{
    /// <summary>
    /// Analyzes the types in the provided analysis result and identifies relationships between them.
    /// </summary>
    /// <remarks>
    /// Relationships are determined by examining base types, implemented interfaces, and type references
    /// in fields, properties, methods, and parameters. Only relationships between types present in the
    /// analysis result are included; external types (e.g., BCL types) are ignored.
    /// </remarks>
    /// <param name="result">The analysis result containing the types to analyze for relationships. Cannot be null.</param>
    /// <returns>A list of <see cref="RelationshipData"/> objects representing the discovered relationships.
    /// Returns an empty list if no relationships are found.</returns>
    List<RelationshipData> ResolveRelationships(AnalysisResult result);
}