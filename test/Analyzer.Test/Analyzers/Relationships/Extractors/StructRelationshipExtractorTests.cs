using Analyzer.Analyzers.Relationships;
using Analyzer.Analyzers.Relationships.Extractors;
using Analyzer.Models;
using Moq;
using Shouldly;

namespace Analyzer.Test.Analyzers.Relationships.Extractors;

public class StructRelationshipExtractorTests
{
    private readonly Mock<ITypeNameResolver> _resolverMock;

    public StructRelationshipExtractorTests()
    {
        _resolverMock = new Mock<ITypeNameResolver>();
    }

    [Fact]
    public void ExtractRelationships_ReturnsImplementation_WhenBaseTypeResolves()
    {
        // Arrange
        _resolverMock.Setup(r => r.ResolveTypeName("IMarker", It.IsAny<Dictionary<string, TypeData>>()))
            .Returns("App.IMarker");
        _resolverMock.Setup(r => r.ExtractTypesFromGeneric(It.IsAny<string>()))
            .Returns<string>(s => [s]);

        var extractor = new StructRelationshipExtractor(_resolverMock.Object);
        var structData = new StructData
        {
            Name = "Payload",
            Namespace = "App",
            BaseTypes = ["IMarker"]
        };

        var typeLookup = new Dictionary<string, TypeData>
        {
            { "App.IMarker", new InterfaceData { Name = "IMarker", Namespace = "App" } }
        };

        // Act
        var result = extractor.ExtractRelationships(
            structData,
            typeLookup,
            existingRelationships: []);

        // Assert
        result.Count.ShouldBe(1);
        result[0].Type.ShouldBe(RelationshipType.Implementation);
        result[0].Source.ShouldBe("App.Payload");
        result[0].Target.ShouldBe("App.IMarker");
    }

    [Fact]
    public void ExtractRelationships_AddsDependency_WhenMemberTypeResolves()
    {
        // Arrange
        _resolverMock.Setup(r => r.ExtractTypesFromGeneric("DependencyType"))
            .Returns(["DependencyType"]);
        _resolverMock.Setup(r => r.ResolveTypeName("DependencyType", It.IsAny<Dictionary<string, TypeData>>()))
            .Returns("App.DependencyType");

        var extractor = new StructRelationshipExtractor(_resolverMock.Object);
        var structData = new StructData
        {
            Name = "Payload",
            Namespace = "App",
            Fields =
            [
                new FieldData
                {
                    Name = "_dependency",
                    Type = "DependencyType"
                }
            ]
        };

        var typeLookup = new Dictionary<string, TypeData>
        {
            { "App.DependencyType", new ClassData { Name = "DependencyType", Namespace = "App" } }
        };

        var existingPairs = new HashSet<(string Source, string Target)>();

        // Act
        var result = extractor.ExtractRelationships(
            structData,
            typeLookup,
            existingRelationships: existingPairs);

        // Assert
        result.Count.ShouldBe(1);
        result[0].Type.ShouldBe(RelationshipType.Dependency);
        result[0].Source.ShouldBe("App.Payload");
        result[0].Target.ShouldBe("App.DependencyType");
        existingPairs.ShouldContain(("App.Payload", "App.DependencyType"));
    }

    [Fact]
    public void ExtractRelationships_DoesNotAddDependency_WhenRelationshipAlreadyExists()
    {
        // Arrange
        _resolverMock.Setup(r => r.ExtractTypesFromGeneric("DependencyType"))
            .Returns(["DependencyType"]);
        _resolverMock.Setup(r => r.ResolveTypeName("DependencyType", It.IsAny<Dictionary<string, TypeData>>()))
            .Returns("App.DependencyType");

        var extractor = new StructRelationshipExtractor(_resolverMock.Object);
        var structData = new StructData
        {
            Name = "Payload",
            Namespace = "App",
            Properties =
            [
                new PropertyData
                {
                    Name = "Dependency",
                    Type = "DependencyType"
                }
            ]
        };

        var typeLookup = new Dictionary<string, TypeData>
        {
            { "App.DependencyType", new ClassData { Name = "DependencyType", Namespace = "App" } }
        };

        var existingPairs = new HashSet<(string Source, string Target)>
        {
            ("App.Payload", "App.DependencyType")
        };

        // Act
        var result = extractor.ExtractRelationships(
            structData,
            typeLookup,
            existingRelationships: existingPairs);

        // Assert
        result.ShouldBeEmpty();
    }

    [Fact]
    public void ExtractRelationships_IgnoresUnknownBaseType()
    {
        // Arrange
        _resolverMock.Setup(r => r.ResolveTypeName("IUnknown", It.IsAny<Dictionary<string, TypeData>>()))
            .Returns((string?)null);
        _resolverMock.Setup(r => r.ExtractTypesFromGeneric(It.IsAny<string>()))
            .Returns<string>(s => [s]);

        var extractor = new StructRelationshipExtractor(_resolverMock.Object);
        var structData = new StructData
        {
            Name = "Payload",
            Namespace = "App",
            BaseTypes = ["IUnknown"]
        };

        // Act
        var result = extractor.ExtractRelationships(
            structData,
            typeLookup: [],
            existingRelationships: []);

        // Assert
        result.ShouldBeEmpty();
    }
}