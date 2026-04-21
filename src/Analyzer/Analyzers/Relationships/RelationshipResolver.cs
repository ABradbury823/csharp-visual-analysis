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

        // Precompute relationship lookup for O(1) existence checks
        var relationshipLookup = new Dictionary<RelationshipGroup, RelationshipType>();

        foreach (var rel in relationships)
        {
            if (rel.Type != RelationshipType.Inheritance && rel.Type != RelationshipType.Implementation)
            {
                var key = new RelationshipGroup(rel.Source, rel.Target, rel.Type);
                if (!relationshipLookup.ContainsKey(key))
                {
                    relationshipLookup[key] = rel.Type;
                }
            }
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
                    var key = new RelationshipGroup(ancestor, rel.Target, rel.Type);
                    if (relationshipLookup.ContainsKey(key))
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
    /// Groups relationship types into compatible categories for redundancy filtering.
    /// Structural relationships (Association, Aggregation, Composition, Dependency) are treated as interchangeable.
    /// </summary>
    private static RelationshipTypeGroup GetRelationshipTypeGroup(RelationshipType type)
    {
        switch (type)
        {
            case RelationshipType.Association:
            case RelationshipType.Aggregation:
            case RelationshipType.Composition:
            case RelationshipType.Dependency:
                return RelationshipTypeGroup.Structural;
            default:
                return RelationshipTypeGroup.Other;
        }
    }

    /// <summary>
    /// Defines groups of relationship types that are treated as compatible for redundancy filtering.
    /// </summary>
    private enum RelationshipTypeGroup
    {
        /// <summary>
        /// Structural relationships: Association, Aggregation, Composition, Dependency.
        /// These are treated as interchangeable when determining redundancy.
        /// </summary>
        Structural,

        /// <summary>
        /// Other relationship types (e.g., Inheritance, Implementation).
        /// </summary>
        Other
    }

    private struct RelationshipGroup
    {
        public string Source { get; }
        public string Target { get; }
        public RelationshipTypeGroup TypeGroup { get; }
        public RelationshipGroup(string source, string target, RelationshipType type)
        {
            Source = source;
            Target = target;
            TypeGroup = GetRelationshipTypeGroup(type);
        }
    }
}