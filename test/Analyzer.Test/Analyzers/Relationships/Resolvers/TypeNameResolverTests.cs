using Analyzer.Analyzers.Relationships.Resolvers;
using Analyzer.Models;
using Analyzer.Test.DataClasses;
using Shouldly;

namespace Analyzer.Test.Analyzers.Relationships.Resolvers;

public class TypeNameResolverTests
{
    private readonly TypeNameResolver _resolver;

    public TypeNameResolverTests()
    {
        _resolver = new TypeNameResolver();
    }

    #region BuildTypeLookup Tests

    [Fact]
    public void BuildTypeLookup_ShouldIncludeFullyQualifiedName()
    {
        // Arrange
        var name = ClassDataClass.TestClassName;
        var namespaceName = TypeDataClass.TestNamespace;
        var result = new AnalysisResult
        {
            Classes =
            [
                new ClassData
                {
                    Name = name,
                    Namespace = namespaceName
                }
            ],
        };
        var resolver = new TypeNameResolver();

        // Act
        var lookup = resolver.BuildTypeLookup(result);

        // Assert
        lookup.ShouldContainKey($"{namespaceName}.{name}");
        lookup[$"{namespaceName}.{name}"].FullyQualifiedName.ShouldBe($"{namespaceName}.{name}");
    }

    [Fact]
    public void BuildTypeLookup_ShouldIncludeSimpleName()
    {
        // Arrange
        var name = ClassDataClass.TestClassName;
        var namespaceName = TypeDataClass.TestNamespace;
        var result = new AnalysisResult
        {
            Classes =
            [
                new ClassData
                {
                    Name = name,
                    Namespace = namespaceName
                }
            ],
        };
        var resolver = new TypeNameResolver();

        // Act
        var lookup = resolver.BuildTypeLookup(result);

        // Assert
        lookup.ShouldContainKey(name);
        lookup[name].FullyQualifiedName.ShouldBe($"{namespaceName}.{name}");
    }

    [Fact]
    public void BuildTypeLookup_ShouldIncludeAllTypes()
    {
        // Arrange
        var className = ClassDataClass.TestClassName;
        var structName = StructDataClass.TestStructName;
        var interfaceName = InterfaceDataClass.TestInterfaceName;
        var enumName = EnumDataClass.TestEnumName;
        var namespaceName = TypeDataClass.TestNamespace;
        var result = new AnalysisResult
        {
            Classes =
            [
                new ClassData
                {
                    Name = className,
                    Namespace = namespaceName
                }
            ],
            Structs =
            [
                new StructData
                {
                    Name = structName,
                    Namespace = namespaceName
                }
            ],
            Interfaces =
            [
                new InterfaceData
                {
                    Name = interfaceName,
                    Namespace = namespaceName
                }
            ],
            Enums =
            [
                new EnumData
                {
                    Name = enumName,
                    Namespace = namespaceName
                }
            ]
        };
        var resolver = new TypeNameResolver();

        // Act
        var lookup = resolver.BuildTypeLookup(result);

        // Assert
        lookup.Count.ShouldBe(8);
        lookup.ShouldContainKey($"{namespaceName}.{className}");
        lookup.ShouldContainKey($"{namespaceName}.{structName}");
        lookup.ShouldContainKey($"{namespaceName}.{interfaceName}");
        lookup.ShouldContainKey($"{namespaceName}.{enumName}");
    }

    [Fact]
    public void BuildTypeLookup_ShouldHandleGlobalNamespace()
    {
        // Arrange
        var name = ClassDataClass.TestClassName;
        var result = new AnalysisResult
        {
            Classes =
            [
                new ClassData
                {
                    Name = name,
                    Namespace = string.Empty
                }
            ],
        };
        var resolver = new TypeNameResolver();

        // Act
        var lookup = resolver.BuildTypeLookup(result);

        // Assert
        lookup.ShouldContainKey(name);
        lookup[name].FullyQualifiedName.ShouldBe(name);
    }

    [Fact]
    public void BuildTypeLookup_ShouldPreferFirstEncountered_WhenDuplicateSimpleNameExists()
    {
        // Arrange
        var name = ClassDataClass.TestClassName;
        var namespace1 = $"{TypeDataClass.TestNamespace}.Sub1";
        var namespace2 = $"{TypeDataClass.TestNamespace}.Sub2";
        var result = new AnalysisResult
        {
            Classes =
            [
                new ClassData
                {
                    Name = name,
                    Namespace = namespace1
                },
                new ClassData
                {
                    Name = name,
                    Namespace = namespace2
                }
            ],
        };
        var resolver = new TypeNameResolver();

        // Act
        var lookup = resolver.BuildTypeLookup(result);

        // Assert
        lookup.ShouldContainKey($"{namespace1}.{name}");
        lookup.ShouldContainKey($"{namespace2}.{name}");
        lookup[name].FullyQualifiedName.ShouldBe($"{namespace1}.{name}");
    }

    [Fact]
    public void BuildTypeLookup_EmptyResult_ShouldReturnEmptyLookup()
    {
        // Arrange
        var result = new AnalysisResult();

        // Act
        var lookup = _resolver.BuildTypeLookup(result);

        // Assert
        lookup.ShouldBeEmpty();
    }
    #endregion

    #region ResolveTypeName Tests
    [Fact]
    public void ResolveTypeName_ShouldReturnFullyQualifiedName_WhenExactSimpleNameMatchFound()
    {
        // Arrange
        var name = ClassDataClass.TestClassName;
        var namespaceName = TypeDataClass.TestNamespace;
        var result = new AnalysisResult
        {
            Classes =
            [
                new ClassData
                {
                    Name = name,
                    Namespace = namespaceName
                }
            ],
        };
        var typeLookup = _resolver.BuildTypeLookup(result);

        // Act
        var resolvedName = _resolver.ResolveTypeName(name, typeLookup);

        // Assert
        resolvedName.ShouldBe($"{namespaceName}.{name}");
    }

    [Fact]
    public void ResolveTypeName_ShouldReturnFullyQualifiedName_WhenExactFullyQualifiedNameMatchFound()
    {
        // Arrange
        var name = ClassDataClass.TestClassName;
        var namespaceName = TypeDataClass.TestNamespace;
        var result = new AnalysisResult
        {
            Classes =
            [
                new ClassData
                {
                    Name = name,
                    Namespace = namespaceName
                }
            ],
        };
        var typeLookup = _resolver.BuildTypeLookup(result);

        // Act
        var resolvedName = _resolver.ResolveTypeName($"{namespaceName}.{name}", typeLookup);

        // Assert
        resolvedName.ShouldBe($"{namespaceName}.{name}");
    }

    [Fact]
    public void ResolveTypeName_ShouldReturnNull_WhenNoMatchFound()
    {
        // Arrange
        var name = ClassDataClass.TestClassName;
        var namespaceName = TypeDataClass.TestNamespace;
        var result = new AnalysisResult
        {
            Classes =
            [
                new ClassData
                {
                    Name = name,
                    Namespace = namespaceName
                }
            ],
        };
        var typeLookup = _resolver.BuildTypeLookup(result);

        // Act
        var resolvedName = _resolver.ResolveTypeName("NonExistentType", typeLookup);

        // Assert
        resolvedName.ShouldBeNull();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ResolveTypeName_ShouldReturnNull_WhenInputIsNullOrWhitespace(string? input)
    {
        // Arrange
        var result = new AnalysisResult();
        var typeLookup = _resolver.BuildTypeLookup(result);

        // Act
        var resolvedName = _resolver.ResolveTypeName(input!, typeLookup);

        // Assert
        resolvedName.ShouldBeNull();
    }

    #endregion
}