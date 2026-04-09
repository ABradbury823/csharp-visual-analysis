using Analyzer.Analyzers.Relationships;
using Analyzer.Analyzers.Relationships.Extractors;
using Analyzer.Models;
using Moq;
using Shouldly;

namespace Analyzer.Test.Analyzers.Relationships;

public class RelationshipResolverTests
{
    [Fact]
    public void ResolveRelationships_ShouldBuildLookupAndAggregateAllExtractorResults()
    {
        // Arrange
        var typeNameResolverMock = new Mock<ITypeNameResolver>();
        var classExtractorMock = new Mock<IRelationshipExtractor<ClassData>>();
        var structExtractorMock = new Mock<IRelationshipExtractor<StructData>>();
        var interfaceExtractorMock = new Mock<IRelationshipExtractor<InterfaceData>>();

        var analysisResult = new AnalysisResult
        {
            Classes = [new ClassData { Name = "MyClass", Namespace = "App" }],
            Structs = [new StructData { Name = "MyStruct", Namespace = "App" }],
            Interfaces = [new InterfaceData { Name = "IMyInterface", Namespace = "App" }]
        };

        var typeLookup = new Dictionary<string, TypeData>
        {
            { "App.MyClass", analysisResult.Classes[0] },
            { "App.MyStruct", analysisResult.Structs[0] },
            { "App.IMyInterface", analysisResult.Interfaces[0] }
        };

        var classRelationships = new List<RelationshipData>
        {
            new()
            {
                Source = "App.MyClass",
                Target = "App.IMyInterface",
                Type = RelationshipType.Implementation
            }
        };

        var structRelationships = new List<RelationshipData>
        {
            new()
            {
                Source = "App.MyStruct",
                Target = "App.IMyInterface",
                Type = RelationshipType.Implementation
            }
        };

        var interfaceRelationships = new List<RelationshipData>
        {
            new()
            {
                Source = "App.IMyInterface",
                Target = "App.MyClass",
                Type = RelationshipType.Dependency
            }
        };

        typeNameResolverMock.Setup(r => r.BuildTypeLookup(analysisResult))
            .Returns(typeLookup);

        classExtractorMock.Setup(e => e.ExtractRelationships(
                analysisResult.Classes[0],
                typeLookup,
                It.IsAny<HashSet<(string Source, string Target)>>()))
            .Returns(classRelationships);

        structExtractorMock.Setup(e => e.ExtractRelationships(
                analysisResult.Structs[0],
                typeLookup,
                It.IsAny<HashSet<(string Source, string Target)>>()))
            .Returns(structRelationships);

        interfaceExtractorMock.Setup(e => e.ExtractRelationships(
                analysisResult.Interfaces[0],
                typeLookup,
                It.IsAny<HashSet<(string Source, string Target)>>()))
            .Returns(interfaceRelationships);

        var resolver = new RelationshipResolver(
            typeNameResolverMock.Object,
            classExtractorMock.Object,
            structExtractorMock.Object,
            interfaceExtractorMock.Object);

        // Act
        var result = resolver.ResolveRelationships(analysisResult);

        // Assert
        result.Count.ShouldBe(3);
        result.ShouldContain(r => r.Source == "App.MyClass" && r.Target == "App.IMyInterface" && r.Type == RelationshipType.Implementation);
        result.ShouldContain(r => r.Source == "App.MyStruct" && r.Target == "App.IMyInterface" && r.Type == RelationshipType.Implementation);
        result.ShouldContain(r => r.Source == "App.IMyInterface" && r.Target == "App.MyClass" && r.Type == RelationshipType.Dependency);

        typeNameResolverMock.Verify(r => r.BuildTypeLookup(analysisResult), Times.Once);
        classExtractorMock.Verify(e => e.ExtractRelationships(
            analysisResult.Classes[0],
            typeLookup,
            It.IsAny<HashSet<(string Source, string Target)>>()), Times.Once);
        structExtractorMock.Verify(e => e.ExtractRelationships(
            analysisResult.Structs[0],
            typeLookup,
            It.IsAny<HashSet<(string Source, string Target)>>()), Times.Once);
        interfaceExtractorMock.Verify(e => e.ExtractRelationships(
            analysisResult.Interfaces[0],
            typeLookup,
            It.IsAny<HashSet<(string Source, string Target)>>()), Times.Once);
    }

    [Fact]
    public void ResolveRelationships_ShouldPassSameExistingRelationshipSetToAllExtractors()
    {
        // Arrange
        var typeNameResolverMock = new Mock<ITypeNameResolver>();
        var classExtractorMock = new Mock<IRelationshipExtractor<ClassData>>();
        var structExtractorMock = new Mock<IRelationshipExtractor<StructData>>();
        var interfaceExtractorMock = new Mock<IRelationshipExtractor<InterfaceData>>();

        var analysisResult = new AnalysisResult
        {
            Classes = [new ClassData { Name = "MyClass", Namespace = "App" }],
            Structs = [new StructData { Name = "MyStruct", Namespace = "App" }],
            Interfaces = [new InterfaceData { Name = "IMyInterface", Namespace = "App" }]
        };

        var typeLookup = new Dictionary<string, TypeData>();
        typeNameResolverMock.Setup(r => r.BuildTypeLookup(analysisResult))
            .Returns(typeLookup);

        HashSet<(string Source, string Target)>? classSet = null;
        HashSet<(string Source, string Target)>? structSet = null;
        HashSet<(string Source, string Target)>? interfaceSet = null;

        classExtractorMock
            .Setup(e => e.ExtractRelationships(
                analysisResult.Classes[0],
                typeLookup,
                It.IsAny<HashSet<(string Source, string Target)>>()))
            .Callback<ClassData, Dictionary<string, TypeData>, HashSet<(string Source, string Target)>>((_, _, set) => classSet = set)
            .Returns([]);

        structExtractorMock
            .Setup(e => e.ExtractRelationships(
                analysisResult.Structs[0],
                typeLookup,
                It.IsAny<HashSet<(string Source, string Target)>>()))
            .Callback<StructData, Dictionary<string, TypeData>, HashSet<(string Source, string Target)>>((_, _, set) => structSet = set)
            .Returns([]);

        interfaceExtractorMock
            .Setup(e => e.ExtractRelationships(
                analysisResult.Interfaces[0],
                typeLookup,
                It.IsAny<HashSet<(string Source, string Target)>>()))
            .Callback<InterfaceData, Dictionary<string, TypeData>, HashSet<(string Source, string Target)>>((_, _, set) => interfaceSet = set)
            .Returns([]);

        var resolver = new RelationshipResolver(
            typeNameResolverMock.Object,
            classExtractorMock.Object,
            structExtractorMock.Object,
            interfaceExtractorMock.Object);

        // Act
        _ = resolver.ResolveRelationships(analysisResult);

        // Assert
        classSet.ShouldNotBeNull();
        structSet.ShouldNotBeNull();
        interfaceSet.ShouldNotBeNull();

        ReferenceEquals(classSet, structSet).ShouldBeTrue();
        ReferenceEquals(classSet, interfaceSet).ShouldBeTrue();
    }

    [Fact]
    public void ResolveRelationships_ShouldReturnEmpty_WhenAnalysisResultContainsNoTypes()
    {
        // Arrange
        var typeNameResolverMock = new Mock<ITypeNameResolver>();
        var classExtractorMock = new Mock<IRelationshipExtractor<ClassData>>();
        var structExtractorMock = new Mock<IRelationshipExtractor<StructData>>();
        var interfaceExtractorMock = new Mock<IRelationshipExtractor<InterfaceData>>();

        var analysisResult = new AnalysisResult();
        var typeLookup = new Dictionary<string, TypeData>();

        typeNameResolverMock.Setup(r => r.BuildTypeLookup(analysisResult))
            .Returns(typeLookup);

        var resolver = new RelationshipResolver(
            typeNameResolverMock.Object,
            classExtractorMock.Object,
            structExtractorMock.Object,
            interfaceExtractorMock.Object);

        // Act
        var result = resolver.ResolveRelationships(analysisResult);

        // Assert
        result.ShouldBeEmpty();

        typeNameResolverMock.Verify(r => r.BuildTypeLookup(analysisResult), Times.Once);
        classExtractorMock.Verify(e => e.ExtractRelationships(
            It.IsAny<ClassData>(),
            It.IsAny<Dictionary<string, TypeData>>(),
            It.IsAny<HashSet<(string Source, string Target)>>()), Times.Never);
        structExtractorMock.Verify(e => e.ExtractRelationships(
            It.IsAny<StructData>(),
            It.IsAny<Dictionary<string, TypeData>>(),
            It.IsAny<HashSet<(string Source, string Target)>>()), Times.Never);
        interfaceExtractorMock.Verify(e => e.ExtractRelationships(
            It.IsAny<InterfaceData>(),
            It.IsAny<Dictionary<string, TypeData>>(),
            It.IsAny<HashSet<(string Source, string Target)>>()), Times.Never);
    }
}