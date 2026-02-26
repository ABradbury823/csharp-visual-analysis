using Analyzer.Analyzers;
using Analyzer.Extractors;
using Analyzer.Models;
using Analyzer.Test.Utility;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Moq;
using Shouldly;

namespace Analyzer.Test.Analyzers;

public class StructAnalyzerTests
{
    [Fact]
    public void CanHandle_ShouldReturnTrueForStructDeclaration()
    {
        // Arrange
        var sourceCode = "public struct TestStruct { }";
        var structDecl = SyntaxHelper<StructDeclarationSyntax>.GetMemberDeclaration(sourceCode);
        var analyzer = new StructAnalyzer(
            Mock.Of<IFieldExtractor>(), 
            Mock.Of<IPropertyExtractor>(), 
            Mock.Of<IMethodExtractor>());

        // Act
        var result = analyzer.CanHandle(structDecl);

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void CanHandle_ShouldReturnFalseForNonStructDeclaration()
    {
        // Arrange
        var sourceCode = "public class TestClass { }";
        var classDecl = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(sourceCode);
        var analyzer = new StructAnalyzer(
            Mock.Of<IFieldExtractor>(), 
            Mock.Of<IPropertyExtractor>(), 
            Mock.Of<IMethodExtractor>());

        // Act
        var result = analyzer.CanHandle(classDecl);

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void Analyze_ShouldExtractStructData()
    {
        // Arrange
        var sourceCode = @"
            public struct TestStruct 
            { 
                private int _field; 
                public int Property { get; set; } 
                public void Method() { } 
            }";
        var structDecl = SyntaxHelper<StructDeclarationSyntax>.GetMemberDeclaration(sourceCode);
        var defaultVisibility = SyntaxHelper<StructDeclarationSyntax>.DefaultVisibility;

        var fieldExtractorMock = new Mock<IFieldExtractor>();
        fieldExtractorMock.Setup(e => e.ExtractFields(It.IsAny<StructDeclarationSyntax>(), It.IsAny<Visibility>()))
            .Returns([ new FieldData { Name = "_field" } ]);
        var propertyExtractorMock = new Mock<IPropertyExtractor>();
        propertyExtractorMock.Setup(e => e.ExtractProperties(It.IsAny<StructDeclarationSyntax>(), It.IsAny<Visibility>()))
            .Returns([ new PropertyData { Name = "Property" } ]);
        var methodExtractorMock = new Mock<IMethodExtractor>();
        methodExtractorMock.Setup(e => e.ExtractMethods(It.IsAny<StructDeclarationSyntax>(), It.IsAny<Visibility>()))
            .Returns([ new MethodData { Name = "Method" } ]);
        var analyzer = new StructAnalyzer(
            fieldExtractorMock.Object, 
            propertyExtractorMock.Object, 
            methodExtractorMock.Object);

        // Act
        var result = analyzer.Analyze(structDecl);

        // Assert
        result.Name.ShouldBe("TestStruct");
        result.Fields.ShouldHaveSingleItem().Name.ShouldBe("_field");
        fieldExtractorMock.Verify(e => e.ExtractFields(structDecl, defaultVisibility), Times.Once);
        result.Properties.ShouldHaveSingleItem().Name.ShouldBe("Property");
        propertyExtractorMock.Verify(e => e.ExtractProperties(structDecl, defaultVisibility), Times.Once);
        result.Methods.ShouldHaveSingleItem().Name.ShouldBe("Method");
        methodExtractorMock.Verify(e => e.ExtractMethods(structDecl, defaultVisibility), Times.Once);
    }

    [Fact]
    public void Analyze_ShouldThrowArgumentExceptionForNonStructDeclaration()
    {
        // Arrange
        var sourceCode = "public class TestClass { }";
        var structDecl = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(sourceCode);

        var analyzer = new StructAnalyzer(
            Mock.Of<IFieldExtractor>(), 
            Mock.Of<IPropertyExtractor>(), 
            Mock.Of<IMethodExtractor>());

        // Act & Assert
        Should.Throw<ArgumentException>(() => analyzer.Analyze(structDecl));
    }
}
