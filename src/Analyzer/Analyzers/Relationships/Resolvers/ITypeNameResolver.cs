using Analyzer.Models;

namespace Analyzer.Analyzers.Relationships.Resolvers;

/// <summary>
/// Resolves type name strings to fully qualified names by matching against known types.
/// </summary>
public interface ITypeNameResolver
{
    /// <summary>
    /// Builds a lookup dictionary of all types in the analysis result.
    /// </summary>
    Dictionary<string, TypeData> BuildTypeLookup(AnalysisResult result);

    /// <summary>
    /// Attempts to resolve a type name string to a fully qualified name of a known type.
    /// </summary>
    string? ResolveTypeName(string typeName, Dictionary<string, TypeData> typeLookup);

    /// <summary>
    /// Extracts type names from generic syntax.
    /// </summary>
    List<string> ExtractTypesFromGeneric(string typeString);
}