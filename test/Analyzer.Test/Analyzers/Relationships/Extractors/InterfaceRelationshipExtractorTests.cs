using Analyzer.Analyzers.Relationships;
using Analyzer.Analyzers.Relationships.Extractors;
using Analyzer.Models;
using Moq;
using Shouldly;

namespace Analyzer.Test.Analyzers.Relationships.Extractors;

public class InterfaceRelationshipExtractorTests
{
    private readonly Mock<ITypeNameResolver> _resolverMock;

    public InterfaceRelationshipExtractorTests()
    {
        _resolverMock = new Mock<ITypeNameResolver>();
    }

    [Fact]
    public void ExtractRelationships_ReturnsInheritance_WhenBaseTypeResolves()
    {
        // Arrange
        _resolverMock.Setup(r => r.ResolveTypeName("IBase", It.IsAny<Dictionary<string, TypeData>>()))
            .Returns("App.IBase");
        _resolverMock.Setup(r => r.ExtractTypesFromGeneric(It.IsAny<string>()))
            .Returns<string>(s => [s]);

        var extractor = new InterfaceRelationshipExtractor(_resolverMock.Object);
        var interfaceData = new InterfaceData
        {
            Name = "IDerived",
            Namespace = "App",
            BaseTypes = ["IBase"]
        };

        var typeLookup = new Dictionary<string, TypeData>
        {
            { "App.IBase", new InterfaceData { Name = "IBase", Namespace = "App" } }
        };

        // Act
        var result = extractor.ExtractRelationships(
            interfaceData,
            typeLookup,
            existingRelationships: []);

        // Assert
        result.Count.ShouldBe(1);
        result[0].Type.ShouldBe(RelationshipType.Inheritance);
        result[0].Source.ShouldBe("App.IDerived");
        result[0].Target.ShouldBe("App.IBase");
    }

    [Fact]
    public void ExtractRelationships_AddsDependency_WhenMemberTypeResolves()
    {
        // Arrange
        _resolverMock.Setup(r => r.ExtractTypesFromGeneric("DependencyType"))
            .Returns(["DependencyType"]);
        _resolverMock.Setup(r => r.ExtractTypesFromGeneric(It.IsAny<string>()))
            .Returns<string>(s => [s]);
        _resolverMock.Setup(r => r.ResolveTypeName("DependencyType", It.IsAny<Dictionary<string, TypeData>>()))
            .Returns("App.DependencyType");

        var extractor = new InterfaceRelationshipExtractor(_resolverMock.Object);
        var interfaceData = new InterfaceData
        {
            Name = "IConsumer",
            Namespace = "App",
            Methods =
            [
                new MethodData
                {
                    Name = "Consume",
                    ReturnType = "void",
                    Parameters =
                    [
                        new ParameterData
                        {
                            Name = "dependency",
                            Type = "DependencyType"
                        }
                    ]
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
            interfaceData,
            typeLookup,
            existingRelationships: existingPairs);

        // Assert
        result.Count.ShouldBe(1);
        result[0].Type.ShouldBe(RelationshipType.Dependency);
        result[0].Source.ShouldBe("App.IConsumer");
        result[0].Target.ShouldBe("App.DependencyType");
        existingPairs.ShouldContain(("App.IConsumer", "App.DependencyType"));
    }

    [Fact]
    public void ExtractRelationships_DoesNotAddDependency_WhenRelationshipAlreadyExists()
    {
        // Arrange
        _resolverMock.Setup(r => r.ExtractTypesFromGeneric("DependencyType"))
            .Returns(["DependencyType"]);
        _resolverMock.Setup(r => r.ResolveTypeName("DependencyType", It.IsAny<Dictionary<string, TypeData>>()))
            .Returns("App.DependencyType");

        var extractor = new InterfaceRelationshipExtractor(_resolverMock.Object);
        var interfaceData = new InterfaceData
        {
            Name = "IConsumer",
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
            ("App.IConsumer", "App.DependencyType")
        };

        // Act
        var result = extractor.ExtractRelationships(
            interfaceData,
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

        var extractor = new InterfaceRelationshipExtractor(_resolverMock.Object);
        var interfaceData = new InterfaceData
        {
            Name = "IDerived",
            Namespace = "App",
            BaseTypes = ["IUnknown"]
        };

        // Act
        var result = extractor.ExtractRelationships(
            interfaceData,
            typeLookup: [],
            existingRelationships: []);

        // Assert
        result.ShouldBeEmpty();
    }
}