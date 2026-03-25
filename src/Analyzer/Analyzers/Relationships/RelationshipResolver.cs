using Analyzer.Models;

namespace Analyzer.Analyzers.Relationships;

public class RelationshipResolver : IRelationshipResolver
{

    public List<RelationshipData> ResolveRelationships(AnalysisResult result)
    {
        var relationships = new List<RelationshipData>();

        // build lookup dictionaries for each type
        var typesByFqn = BuildTypeLookup(result);
        var interfaceNames = result.Interfaces
            .Select(i => i.FullyQualifiedName)
            .ToHashSet();

        // resolve inheritance and implementation
        relationships.AddRange(ResolveBaseTypeRelationships(result, typesByFqn, interfaceNames));

        // resolve dependency
        relationships.AddRange(ResolveDependencyRelationships(result, typesByFqn));

        return relationships;
    }

    private Dictionary<string, TypeData> BuildTypeLookup(AnalysisResult result)
    {
        var lookup = new Dictionary<string, TypeData>();

        var allTypes = result.Classes.Cast<TypeData>()
            .Concat(result.Enums)
            .Concat(result.Interfaces)
            .Concat(result.Structs);

        foreach (var type in allTypes)
        {
            // add by fully-qualified name
            lookup[type.FullyQualifiedName] = type;

            // also add by simple name if not already in lookup
            if (!lookup.ContainsKey(type.Name))
            {
                lookup[type.Name] = type;
            }
        }

        return lookup;
    }
}
