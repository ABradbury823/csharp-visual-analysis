using Analyzer.Analyzers.Relationships.Extractors;
using Analyzer.Models;

namespace Analyzer.Analyzers.Relationships;

/// <summary>
/// Orchestrates the resolution of relationships between types in an analysis result.
/// Delegates extraction to type-specific extractors.
/// </summary>
public class RelationshipResolver : IRelationshipResolver
{
    private readonly ITypeNameResolver _typeNameResolver;
    private readonly IRelationshipExtractor<ClassData> _classExtractor;
    private readonly IRelationshipExtractor<StructData> _structExtractor;
    private readonly IRelationshipExtractor<InterfaceData> _interfaceExtractor;

    /// <summary>
    /// Initializes a new instance with default implementations.
    /// </summary>
    public RelationshipResolver()
        : this(new TypeNameResolver())
    {
    }

    /// <summary>
    /// Initializes a new instance with the specified type name resolver.
    /// </summary>
    public RelationshipResolver(ITypeNameResolver typeNameResolver)
    {
        _typeNameResolver = typeNameResolver;
        _classExtractor = new ClassRelationshipExtractor(typeNameResolver);
        _structExtractor = new StructRelationshipExtractor(typeNameResolver);
        _interfaceExtractor = new InterfaceRelationshipExtractor(typeNameResolver);
    }

    /// <summary>
    /// Initializes a new instance with the specified extractors (for testing).
    /// </summary>
    public RelationshipResolver(
        ITypeNameResolver typeNameResolver,
        IRelationshipExtractor<ClassData> classExtractor,
        IRelationshipExtractor<StructData> structExtractor,
        IRelationshipExtractor<InterfaceData> interfaceExtractor)
    {
        _typeNameResolver = typeNameResolver;
        _classExtractor = classExtractor;
        _structExtractor = structExtractor;
        _interfaceExtractor = interfaceExtractor;
    }

    /// <summary>
    /// Analyzes the types in the provided analysis result and identifies relationships between them.
    /// </summary>
    public List<RelationshipData> ResolveRelationships(AnalysisResult result)
    {
        var typeLookup = _typeNameResolver.BuildTypeLookup(result);

        var relationships = new List<RelationshipData>();
        var existingPairs = new HashSet<(string Source, string Target)>();

        // Extract relationships from classes
        foreach (var classData in result.Classes)
        {
            relationships.AddRange(_classExtractor.ExtractRelationships(
                classData,
                typeLookup,
                existingPairs));
        }

        // Extract relationships from structs
        foreach (var structData in result.Structs)
        {
            relationships.AddRange(_structExtractor.ExtractRelationships(
                structData,
                typeLookup,
                existingPairs));
        }

        // Extract relationships from interfaces
        foreach (var interfaceData in result.Interfaces)
        {
            relationships.AddRange(_interfaceExtractor.ExtractRelationships(
                interfaceData,
                typeLookup,
                existingPairs));
        }

        return FilterRedundantRelationships(relationships);
    }

    /// <summary>
    /// Filters out redundant dependency/association relationships where both a base class 
    /// and its derived class have the same relationship to a target.
    /// Keeps only the relationship from the base class (ancestor in the hierarchy).
    /// </summary>
    private static List<RelationshipData> FilterRedundantRelationships(
        List<RelationshipData> relationships)
    {
        // Build inheritance hierarchy map: derived -> bases
        var baseClasses = new Dictionary<string, HashSet<string>>();

        foreach (var rel in relationships)
        {
            if (rel.Type == RelationshipType.Inheritance || rel.Type == RelationshipType.Implementation)
            {
                if (!baseClasses.TryGetValue(rel.Source, out HashSet<string>? baseSet))
                {
                    baseSet = [];
                    baseClasses[rel.Source] = baseSet;
                }

                baseSet.Add(rel.Target);
            }
        }

        var allAncestors = new Dictionary<string, HashSet<string>>();
        foreach (var type in baseClasses.Keys)
        {
            allAncestors[type] = GetAllAncestors(type, baseClasses);
        }

        // Filter out redundant dependency/association relationships
        var filtered = new List<RelationshipData>();

        foreach (var rel in relationships)
        {
            // Always keep hierarchy relationships
            if (rel.Type == RelationshipType.Inheritance || rel.Type == RelationshipType.Implementation)
            {
                filtered.Add(rel);
                continue;
            }

            // For dependency/association/aggregation/composition:
            // Check if any ancestor of the source already has this relationship
            bool isRedundant = false;

            if (allAncestors.TryGetValue(rel.Source, out var ancestors))
            {
                foreach (var ancestor in ancestors)
                {
                    // Check if ancestor -> same target with same or compatible type
                    bool ancestorHasSameRelationship = relationships.Any(r =>
                        r.Source == ancestor &&
                        r.Target == rel.Target &&
                        IsCompatibleRelationshipType(r.Type, rel.Type));

                    if (ancestorHasSameRelationship)
                    {
                        isRedundant = true;
                        break;
                    }
                }
            }

            if (!isRedundant)
            {
                filtered.Add(rel);
            }
        }

        return filtered;
    }

    /// <summary>
    /// Computes all ancestors (base classes/interfaces) of a type.
    /// </summary>
    private static HashSet<string> GetAllAncestors(
        string type,
        Dictionary<string, HashSet<string>> baseClasses)
    {
        var ancestors = new HashSet<string>();
        var queue = new Queue<string>();

        if (baseClasses.TryGetValue(type, out var directBases))
        {
            foreach (var baseType in directBases)
            {
                queue.Enqueue(baseType);
                ancestors.Add(baseType);
            }
        }

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (baseClasses.TryGetValue(current, out var currentBases))
            {
                foreach (var baseType in currentBases)
                {
                    if (ancestors.Add(baseType))
                    {
                        queue.Enqueue(baseType);
                    }
                }
            }
        }

        return ancestors;
    }

    /// <summary>
    /// Determines if two relationship types are compatible for redundancy filtering.
    /// Structural relationships (Association, Aggregation, Composition) are treated as interchangeable.
    /// </summary>
    private static bool IsCompatibleRelationshipType(RelationshipType type1, RelationshipType type2)
    {
        if (type1 == type2)
        {
            return true;
        }

        // Treat all structural relationships as equivalent for filtering purposes
        var structuralTypes = new[]
        {
            RelationshipType.Association,
            RelationshipType.Aggregation,
            RelationshipType.Composition,
            RelationshipType.Dependency
        };

        return structuralTypes.Contains(type1) && structuralTypes.Contains(type2);
    }
}