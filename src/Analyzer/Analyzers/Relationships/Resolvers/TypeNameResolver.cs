using Analyzer.Models;
using System.Text.RegularExpressions;

namespace Analyzer.Analyzers.Relationships.Resolvers;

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

        return null;
    }

    /// <summary>
    /// Extracts type names from generic syntax (e.g., "List&lt;MyType&gt;" returns ["List", "MyType"]).
    /// Also handles nested generics like "Dictionary&lt;string, List&lt;MyType&gt;&gt;".
    /// </summary>
    public List<string> ExtractTypesFromGeneric(string typeString)
    {
        var types = new List<string>();

        // Match the main type name (before '<')
        //var mainTypeMatch = Regex.Match(typeString, @"^([^<\[\]]+)");
        //if (mainTypeMatch.Success)
        //{
        //    types.Add(mainTypeMatch.Groups[1].Value.Trim());
        //}

        // Extract type arguments without the angle brackets
        var genericMatches = Regex.Matches(typeString, @"([^<>]+)");
        foreach (Match match in genericMatches)
        {
            var innerTypes = match.Groups[1].Value.Split(',');
            foreach (var innerType in innerTypes)
            {
                var trimmed = innerType.Trim();
                // Recursively handle nested generics
                if (trimmed.Contains('<'))
                {
                    types.AddRange(ExtractTypesFromGeneric(trimmed));
                }
                else
                {
                    types.Add(trimmed);
                }
            }
        }

        return types;
    }
}