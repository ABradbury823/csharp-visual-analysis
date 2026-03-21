using Analyzer.Extractors.Common;
using Analyzer.Test.Utility;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Shouldly;

namespace Analyzer.Test.Extractors.Common;

public class NamespaceExtractorTests
{
    [Fact]
    public void ExtractNamespace_ReturnsNamespace_WhenTypeInFileScopedNamespace()
    {
        // Arrange
        const string source = """
            namespace Sample.Project;

            public class MyClass
            {
            }
            """;

        var classDeclaration = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(source);

        // Act
        var result = NamespaceExtractor.ExtractNamespace(classDeclaration);

        // Assert
        result.ShouldBe("Sample.Project");
    }

    [Fact]
    public void ExtractNamespace_ReturnsNamespace_WhenTypeInBlockScopedNamespace()
    {
        // Arrange
        const string source = """
            namespace Sample.Project
            {
                public struct MyStruct
                {
                }
            }
            """;

        var structDeclaration = SyntaxHelper<StructDeclarationSyntax>.GetMemberDeclaration(source);

        // Act
        var result = NamespaceExtractor.ExtractNamespace(structDeclaration);

        // Assert
        result.ShouldBe("Sample.Project");
    }

    [Fact]
    public void ExtractNamespace_ReturnsNamespace_WhenTypeInQualifiedBlockScopedNamespace()
    {
        // Arrange
        const string source = """
            namespace Outer.Inner
            {
                public interface IMyInterface
                {
                }
            }
            """;

        var interfaceDeclaration = SyntaxHelper<InterfaceDeclarationSyntax>.GetMemberDeclaration(source);

        // Act
        var result = NamespaceExtractor.ExtractNamespace(interfaceDeclaration);

        // Assert
        result.ShouldBe("Outer.Inner");
    }

    [Fact]
    public void ExtractNamespace_ReturnsCorrectNamespace_WhenNestedNamespaces()
    {
        // Arrange
        const string source = """
            namespace Outer
            {
                namespace Inner
                {
                    public class MyClass
                    {
                    }
                }
            }
            """;

        var classDeclaration = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(source);

        // Act
        var result = NamespaceExtractor.ExtractNamespace(classDeclaration);

        // Assert
        result.ShouldBe("Outer.Inner");
    }

    [Fact]
    public void ExtractNamespace_ReturnsCorrectNamespace_WhenMultipleNamespaces()
    {
        // Arrange
        const string source = """
            namespace Interfaces
            {
                public interface IMyInterface
                {
                }
            }

            namespace Classes
            {
                public class MyClass
                {
                }   
            }
            """;
        var interfaceDeclaration = SyntaxHelper<InterfaceDeclarationSyntax>.GetMemberDeclaration(source);
        var classDeclaration = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(source);

        // Act
        var interfaceResult = NamespaceExtractor.ExtractNamespace(interfaceDeclaration);
        var classResult = NamespaceExtractor.ExtractNamespace(classDeclaration);

        // Assert
        interfaceResult.ShouldBe("Interfaces");
        classResult.ShouldBe("Classes");
    }

    [Fact]
    public void ExtractNamespace_ReturnsEmptyString_WhenTypeInGlobalNamespace()
    {
        // Arrange
        const string source = """
            public class GlobalType
            {
            }
            """;

        var classDeclaration = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(source);

        // Act
        var result = NamespaceExtractor.ExtractNamespace(classDeclaration);

        // Assert
        result.ShouldBe(string.Empty);
    }
}