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

        return relationships;
    }
}