using Analyzer.Analyzers.Relationships;
using Analyzer.Analyzers.Relationships.Extractors;
using Analyzer.Models;
using Shouldly;

namespace Analyzer.Test.Analyzers.Relationships;

public class RelationshipResolverIntegrationTests
{
    [Fact]
    public void ResolveRelationships_ShouldProduceExpectedRelationships_WithRealImplementations()
    {
        // Arrange
        var result = new AnalysisResult
        {
            Classes =
            [
                new ClassData
                {
                    Name = "BaseClass",
                    Namespace = "App"
                },
                new ClassData
                {
                    Name = "DependencyType",
                    Namespace = "App"
                },
                new ClassData
                {
                    Name = "DerivedClass",
                    Namespace = "App",
                    BaseTypes = ["BaseClass", "IMyInterface"],
                    Fields =
                    [
                        new FieldData
                        {
                            Name = "_dep",
                            Type = "DependencyType"
                        }
                    ]
                }
            ],
            Structs =
            [
                new StructData
                {
                    Name = "Payload",
                    Namespace = "App",
                    BaseTypes = ["IMyInterface"],
                    Properties =
                    [
                        new PropertyData
                        {
                            Name = "Dep",
                            Type = "DependencyType"
                        }
                    ]
                }
            ],
            Interfaces =
            [
                new InterfaceData
                {
                    Name = "IMyInterface",
                    Namespace = "App"
                },
                new InterfaceData
                {
                    Name = "IDerivedInterface",
                    Namespace = "App",
                    BaseTypes = ["IMyInterface"],
                    Methods =
                    [
                        new MethodData
                        {
                            Name = "GetDep",
                            ReturnType = "DependencyType",
                            Parameters = []
                        }
                    ]
                }
            ]
        };

        var resolver = new RelationshipResolver(
            new TypeNameResolver(),
            new ClassRelationshipExtractor(new TypeNameResolver()),
            new StructRelationshipExtractor(new TypeNameResolver()),
            new InterfaceRelationshipExtractor(new TypeNameResolver()));

        // Act
        var relationships = resolver.ResolveRelationships(result);

        // Assert
        relationships.ShouldContain(r =>
            r.Source == "App.DerivedClass" &&
            r.Target == "App.BaseClass" &&
            r.Type == RelationshipType.Inheritance);

        relationships.ShouldContain(r =>
            r.Source == "App.DerivedClass" &&
            r.Target == "App.IMyInterface" &&
            r.Type == RelationshipType.Implementation);

        relationships.ShouldContain(r =>
            r.Source == "App.DerivedClass" &&
            r.Target == "App.DependencyType" &&
            r.Type == RelationshipType.Dependency);

        relationships.ShouldContain(r =>
            r.Source == "App.Payload" &&
            r.Target == "App.IMyInterface" &&
            r.Type == RelationshipType.Implementation);

        relationships.ShouldContain(r =>
            r.Source == "App.Payload" &&
            r.Target == "App.DependencyType" &&
            r.Type == RelationshipType.Dependency);

        relationships.ShouldContain(r =>
            r.Source == "App.IDerivedInterface" &&
            r.Target == "App.IMyInterface" &&
            r.Type == RelationshipType.Inheritance);

        relationships.ShouldContain(r =>
            r.Source == "App.IDerivedInterface" &&
            r.Target == "App.DependencyType" &&
            r.Type == RelationshipType.Dependency);
    }

    [Fact]
    public void ResolveRelationships_ShouldDeduplicateDependencyRelationships_FromMultipleMemberReferences()
    {
        // Arrange
        var result = new AnalysisResult
        {
            Classes =
            [
                new ClassData
                {
                    Name = "DependencyType",
                    Namespace = "App"
                },
                new ClassData
                {
                    Name = "Consumer",
                    Namespace = "App",
                    Fields =
                    [
                        new FieldData
                        {
                            Name = "_dep",
                            Type = "DependencyType"
                        }
                    ],
                    Properties =
                    [
                        new PropertyData
                        {
                            Name = "Dep",
                            Type = "DependencyType"
                        }
                    ],
                    Methods =
                    [
                        new MethodData
                        {
                            Name = "Use",
                            ReturnType = "void",
                            Parameters =
                            [
                                new ParameterData
                                {
                                    Name = "dep",
                                    Type = "DependencyType"
                                }
                            ]
                        }
                    ]
                }
            ]
        };

        var resolver = new RelationshipResolver(new TypeNameResolver());

        // Act
        var relationships = resolver.ResolveRelationships(result);

        // Assert
        relationships.Count.ShouldBe(1);
        relationships.ShouldContain(r =>
            r.Source == "App.Consumer" &&
            r.Target == "App.DependencyType" &&
            r.Type == RelationshipType.Dependency);
    }

    [Fact]
    public void ResolveRelationships_ShouldResolveDependencyFromGenericTypeReference()
    {
        // Arrange
        var result = new AnalysisResult
        {
            Classes =
            [
                new ClassData
                {
                    Name = "DependencyType",
                    Namespace = "App"
                },
                new ClassData
                {
                    Name = "Consumer",
                    Namespace = "App",
                    Fields =
                    [
                        new FieldData
                        {
                            Name = "_deps",
                            Type = "List<DependencyType>"
                        }
                    ]
                }
            ]
        };

        var resolver = new RelationshipResolver(new TypeNameResolver());

        // Act
        var relationships = resolver.ResolveRelationships(result);

        // Assert
        relationships.ShouldContain(r =>
            r.Source == "App.Consumer" &&
            r.Target == "App.DependencyType" &&
            r.Type == RelationshipType.Dependency);
    }

    [Fact]
    public void ResolveRelationships_ShouldFilterOutRelationships_WhenBaseAndDerivedHaveSameMemberTypeReference()
    {
        // Arrange
        var result = new AnalysisResult
        {
            Classes =
            [
                new ClassData
                {
                    Name = "BaseClass",
                    Namespace = "App",
                    Fields =
                    [
                        new FieldData
                        {
                            Name = "_dep",
                            Type = "DependencyType"
                        }
                    ]
                },
                new ClassData
                {
                    Name = "DerivedClass",
                    Namespace = "App",
                    BaseTypes = ["BaseClass"],
                    Fields =
                    [
                        new FieldData
                        {
                            Name = "_dep",
                            Type = "DependencyType"
                        }
                    ]
                },
                new ClassData
                {
                    Name = "DependencyType",
                    Namespace = "App"
                }
            ]
        };
        var resolver = new RelationshipResolver(new TypeNameResolver());

        // Act
        var relationships = resolver.ResolveRelationships(result);

        // Assert
        relationships.Count.ShouldBe(2);
        relationships.ShouldContain(r =>
            r.Source == "App.BaseClass" &&
            r.Target == "App.DependencyType" &&
            r.Type == RelationshipType.Dependency);
        relationships.ShouldContain(r =>
            r.Source == "App.DerivedClass" &&
            r.Target == "App.BaseClass" &&
            r.Type == RelationshipType.Inheritance);
    }
}