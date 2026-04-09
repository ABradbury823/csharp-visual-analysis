using Analyzer.Models;
using System.Text.RegularExpressions;

namespace Analyzer.Analyzers.Relationships;

/// <summary>
/// Resolves type name strings to fully qualified names by matching against known types.
/// Handles simple names, fully qualified names, and generic type syntax.
/// </summary>
public class TypeNameResolver : ITypeNameResolver
{
    /// <summary>
    /// Builds a lookup dictionary of all types in the analysis result, keyed by both
    /// fully qualified name and simple name for flexible matching.
    /// </summary>
    public Dictionary<string, TypeData> BuildTypeLookup(AnalysisResult result)
    {
        var lookup = new Dictionary<string, TypeData>();

        var allTypes = result.Classes.Cast<TypeData>()
            .Concat(result.Structs)
            .Concat(result.Interfaces)
            .Concat(result.Enums);

        foreach (var type in allTypes)
        {
            // Add by fully qualified name
            lookup[type.FullyQualifiedName] = type;

            // Also add by simple name if not already present (handles unqualified references)
            if (!lookup.ContainsKey(type.Name))
            {
                lookup[type.Name] = type;
            }
        }

        return lookup;
    }

    /// <summary>
    /// Attempts to resolve a type name string to a fully qualified name of a known type.
    /// </summary>
    /// <param name="typeName">The type name to resolve (may be simple or fully qualified).</param>
    /// <param name="typeLookup">Dictionary of known types.</param>
    /// <returns>The fully qualified name if resolved, otherwise null.</returns>
    public string? ResolveTypeName(string typeName, Dictionary<string, TypeData> typeLookup)
    {
        if (string.IsNullOrWhiteSpace(typeName))
            return null;

        // Try exact match (handles fully qualified names and simple names)
        if (typeLookup.TryGetValue(typeName, out var type))
            return type.FullyQualifiedName;

        // try normalizing the type name by removing extra characters (e.g. MyType<T>, MyType[], MyType? etc.)
        var normalizedTypeName = NormalizeTypeName(typeName);
        if (normalizedTypeName != typeName && typeLookup.TryGetValue(normalizedTypeName, out type))
            return type.FullyQualifiedName;

        return null;
    }

    /// <summary>
    /// Removes common additional syntax characters from type names to help with matching (e.g., "MyType<T>" becomes "MyType").
    /// Handles generics, arrays, and nullable types by stripping out characters like <, >, [, ], and ?.
    /// </summary>
    /// <param name="typeName">The type name to normalize.</param>
    /// <returns>The normalized type name.</returns>
    private static string NormalizeTypeName(string typeName)
    {
        // Remove common generic and array syntax characters to help with matching
        return Regex.Replace(typeName, @"<[^<>]*>|\[[\d,]*\]|\?", string.Empty);
    }

    /// <summary>
    /// Extracts type names from generic syntax (e.g., "List&lt;MyType&gt;" returns ["List", "MyType"]).
    /// Also handles nested generics like "Dictionary&lt;string, List&lt;MyType&gt;&gt;".
    /// </summary>
    public List<string> ExtractTypesFromGeneric(string typeString)
    {
        var types = new List<string>();

        // Extract type arguments without the angle brackets
        var genericMatches = Regex.Matches(typeString, @"([^<>]+)");
        foreach (Match match in genericMatches)
        {
            var innerTypes = match.Groups[1].Value.Split(',');
            foreach (var innerType in innerTypes)
            {
                types.Add(innerType.Trim());
            }
        }

        return types;
    }
}