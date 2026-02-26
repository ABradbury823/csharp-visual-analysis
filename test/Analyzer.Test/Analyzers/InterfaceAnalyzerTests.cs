using Analyzer.Analyzers;
using Analyzer.Extractors;
using Analyzer.Models;
using Analyzer.Test.Utility;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Moq;
using Shouldly;

namespace Analyzer.Test.Analyzers;

public class InterfaceAnalyzerTests
{
    [Fact]
    public void CanHandle_ShouldReturnTrueForInterfaceDeclaration()
    {
        // Arrange
        var sourceCode = "public interface ITestInterface { }";
        var interfaceDecl = SyntaxHelper<InterfaceDeclarationSyntax>.GetMemberDeclaration(sourceCode);
        var analyzer = new InterfaceAnalyzer( 
            Mock.Of<IPropertyExtractor>(), 
            Mock.Of<IMethodExtractor>());

        // Act
        var result = analyzer.CanHandle(interfaceDecl);

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void CanHandle_ShouldReturnFalseForNonInterfaceDeclaration()
    {
        // Arrange
        var sourceCode = "public struct TestStruct { }";
        var structDecl = SyntaxHelper<StructDeclarationSyntax>.GetMemberDeclaration(sourceCode);
        var analyzer = new InterfaceAnalyzer( 
            Mock.Of<IPropertyExtractor>(), 
            Mock.Of<IMethodExtractor>());

        // Act
        var result = analyzer.CanHandle(structDecl);

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void Analyze_ShouldExtractInterfaceData()
    {
        // Arrange
        var sourceCode = @"
            public interface ITestInterface  
            {  
                int Property { get; set; } 
                void Method();
            }";
        var interfaceDecl = SyntaxHelper<InterfaceDeclarationSyntax>.GetMemberDeclaration(sourceCode);
        var defaultVisibility = SyntaxHelper<InterfaceDeclarationSyntax>.DefaultVisibility;

        var propertyExtractorMock = new Mock<IPropertyExtractor>();
        propertyExtractorMock.Setup(e => e.ExtractProperties(It.IsAny<InterfaceDeclarationSyntax>(), It.IsAny<Visibility>()))
            .Returns([ new PropertyData { Name = "Property" } ]);
        var methodExtractorMock = new Mock<IMethodExtractor>();
        methodExtractorMock.Setup(e => e.ExtractMethods(It.IsAny<InterfaceDeclarationSyntax>(), It.IsAny<Visibility>()))
            .Returns([ new MethodData { Name = "Method" } ]);
        var analyzer = new InterfaceAnalyzer(
            propertyExtractorMock.Object, 
            methodExtractorMock.Object);

        // Act
        var result = analyzer.Analyze(interfaceDecl);

        // Assert
        result.Name.ShouldBe("ITestInterface");
        result.Properties.ShouldHaveSingleItem().Name.ShouldBe("Property");
        propertyExtractorMock.Verify(e => e.ExtractProperties(interfaceDecl, defaultVisibility), Times.Once);
        result.Methods.ShouldHaveSingleItem().Name.ShouldBe("Method");
        methodExtractorMock.Verify(e => e.ExtractMethods(interfaceDecl, defaultVisibility), Times.Once);
    }

    [Fact]
    public void Analyze_ShouldThrowArgumentExceptionForNonInterfaceDeclaration()
    {
        // Arrange
        var sourceCode = "public struct TestStruct { }";
        var structDecl = SyntaxHelper<StructDeclarationSyntax>.GetMemberDeclaration(sourceCode);

        var analyzer = new InterfaceAnalyzer(
            Mock.Of<IPropertyExtractor>(), 
            Mock.Of<IMethodExtractor>());

        // Act & Assert
        Should.Throw<ArgumentException>(() => analyzer.Analyze(structDecl));
    }
}
