using Analyzer.Analyzers.Relationships;
using Analyzer.Analyzers.Relationships.Extractors;
using Analyzer.Models;
using Moq;
using Shouldly;

namespace Analyzer.Test.Analyzers.Relationships.Extractors;

public class ClassRelationshipExtractorTests
{
    private readonly Mock<ITypeNameResolver> _resolverMock;

    public ClassRelationshipExtractorTests()
    {
        _resolverMock = new Mock<ITypeNameResolver>();
    }

    [Fact]
    public void ExtractRelationships_ReturnsInheritance_WhenBaseTypeResolvesToClass()
    {
        // Arrange
        _resolverMock.Setup(r => r.ResolveTypeName("BaseClass", It.IsAny<Dictionary<string, TypeData>>()))
            .Returns("App.BaseClass");
        _resolverMock.Setup(r => r.ExtractTypesFromGeneric(It.IsAny<string>()))
            .Returns<string>(s => [s]);

        var extractor = new ClassRelationshipExtractor(_resolverMock.Object);
        var classData = new ClassData
        {
            Name = "Child",
            Namespace = "App",
            BaseTypes = ["BaseClass"]
        };

        var typeLookup = new Dictionary<string, TypeData>
        {
            { "App.BaseClass", new ClassData { Name = "BaseClass", Namespace = "App" } }
        };

        // Act
        var result = extractor.ExtractRelationships(
            classData,
            typeLookup,
            existingRelationships: []);

        // Assert
        result.Count.ShouldBe(1);
        result[0].Source.ShouldBe("App.Child");
        result[0].Target.ShouldBe("App.BaseClass");
        result[0].Type.ShouldBe(RelationshipType.Inheritance);
    }

    [Fact]
    public void ExtractRelationships_ReturnsImplementation_WhenBaseTypeResolvesToInterface()
    {
        // Arrange
        _resolverMock.Setup(r => r.ResolveTypeName("IMarker", It.IsAny<Dictionary<string, TypeData>>()))
            .Returns("App.IMarker");
        _resolverMock.Setup(r => r.ExtractTypesFromGeneric(It.IsAny<string>()))
            .Returns<string>(s => [s]);

        var extractor = new ClassRelationshipExtractor(_resolverMock.Object);
        var classData = new ClassData
        {
            Name = "Child",
            Namespace = "App",
            BaseTypes = ["IMarker"]
        };

        var typeLookup = new Dictionary<string, TypeData>
        {
            { "App.IMarker", new InterfaceData { Name = "IMarker", Namespace = "App" } }
        };

        // Act
        var result = extractor.ExtractRelationships(
            classData,
            typeLookup,
            existingRelationships: []);

        // Assert
        result.Count.ShouldBe(1);
        result[0].Type.ShouldBe(RelationshipType.Implementation);
        result[0].Source.ShouldBe("App.Child");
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

        var extractor = new ClassRelationshipExtractor(_resolverMock.Object);
        var classData = new ClassData
        {
            Name = "Consumer",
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
            classData,
            typeLookup,
            existingRelationships: existingPairs);

        // Assert
        result.Count.ShouldBe(1);
        result[0].Type.ShouldBe(RelationshipType.Dependency);
        result[0].Source.ShouldBe("App.Consumer");
        result[0].Target.ShouldBe("App.DependencyType");
        existingPairs.ShouldContain(("App.Consumer", "App.DependencyType"));
    }

    [Fact]
    public void ExtractRelationships_DoesNotAddDependency_WhenRelationshipAlreadyExists()
    {
        // Arrange
        _resolverMock.Setup(r => r.ExtractTypesFromGeneric("DependencyType"))
            .Returns(["DependencyType"]);
        _resolverMock.Setup(r => r.ResolveTypeName("DependencyType", It.IsAny<Dictionary<string, TypeData>>()))
            .Returns("App.DependencyType");

        var extractor = new ClassRelationshipExtractor(_resolverMock.Object);
        var classData = new ClassData
        {
            Name = "Consumer",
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
            ("App.Consumer", "App.DependencyType")
        };

        // Act
        var result = extractor.ExtractRelationships(
            classData,
            typeLookup,
            existingRelationships: existingPairs);

        // Assert
        result.ShouldBeEmpty();
    }

    [Fact]
    public void ExtractRelationships_IgnoresUnknownBaseType()
    {
        // Arrange
        _resolverMock.Setup(r => r.ResolveTypeName("UnknownBase", It.IsAny<Dictionary<string, TypeData>>()))
            .Returns((string?)null);
        _resolverMock.Setup(r => r.ExtractTypesFromGeneric(It.IsAny<string>()))
            .Returns<string>(s => [s]);

        var extractor = new ClassRelationshipExtractor(_resolverMock.Object);
        var classData = new ClassData
        {
            Name = "Child",
            Namespace = "App",
            BaseTypes = ["UnknownBase"]
        };

        // Act
        var result = extractor.ExtractRelationships(
            classData,
            typeLookup: [],
            existingRelationships: []);

        // Assert
        result.ShouldBeEmpty();
    }
}