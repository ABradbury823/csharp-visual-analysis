using Analyzer.Analyzers;
using Analyzer.Extractors;
using Analyzer.Models;
using Analyzer.Test.Utility;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Moq;
using Shouldly;

namespace Analyzer.Test.Analyzers;

public class ClassAnalyzerTests
{
    [Fact]
    public void CanHandle_ShouldReturnTrueForClassDeclaration()
    {
        // Arrange
        var sourceCode = "public class TestClass { }";
        var classDecl = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(sourceCode);
        var analyzer = new ClassAnalyzer(
            Mock.Of<IFieldExtractor>(), 
            Mock.Of<IPropertyExtractor>(), 
            Mock.Of<IMethodExtractor>());

        // Act
        var result = analyzer.CanHandle(classDecl);

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void CanHandle_ShouldReturnFalseForNonClassDeclaration()
    {
        // Arrange
        var sourceCode = "public struct TestStruct { }";
        var structDecl = SyntaxHelper<StructDeclarationSyntax>.GetMemberDeclaration(sourceCode);
        var analyzer = new ClassAnalyzer(
            Mock.Of<IFieldExtractor>(), 
            Mock.Of<IPropertyExtractor>(), 
            Mock.Of<IMethodExtractor>());

        // Act
        var result = analyzer.CanHandle(structDecl);

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void Analyze_ShouldExtractClassData()
    {
        // Arrange
        var sourceCode = @"
            public class TestClass 
            { 
                private int _field; 
                public int Property { get; set; } 
                public void Method() { } 
            }";
        var classDecl = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(sourceCode);
        var defaultVisibility = SyntaxHelper<ClassDeclarationSyntax>.DefaultVisibility;

        var fieldExtractorMock = new Mock<IFieldExtractor>();
        fieldExtractorMock.Setup(e => e.ExtractFields(It.IsAny<ClassDeclarationSyntax>(), It.IsAny<Visibility>()))
            .Returns([ new FieldData { Name = "_field" } ]);
        var propertyExtractorMock = new Mock<IPropertyExtractor>();
        propertyExtractorMock.Setup(e => e.ExtractProperties(It.IsAny<ClassDeclarationSyntax>(), It.IsAny<Visibility>()))
            .Returns([ new PropertyData { Name = "Property" } ]);
        var methodExtractorMock = new Mock<IMethodExtractor>();
        methodExtractorMock.Setup(e => e.ExtractMethods(It.IsAny<ClassDeclarationSyntax>(), It.IsAny<Visibility>()))
            .Returns([ new MethodData { Name = "Method" } ]);
        var analyzer = new ClassAnalyzer(
            fieldExtractorMock.Object, 
            propertyExtractorMock.Object, 
            methodExtractorMock.Object);

        // Act
        var result = analyzer.Analyze(classDecl);

        // Assert
        result.Name.ShouldBe("TestClass");
        result.Fields.ShouldHaveSingleItem().Name.ShouldBe("_field");
        fieldExtractorMock.Verify(e => e.ExtractFields(classDecl, defaultVisibility), Times.Once);
        result.Properties.ShouldHaveSingleItem().Name.ShouldBe("Property");
        propertyExtractorMock.Verify(e => e.ExtractProperties(classDecl, defaultVisibility), Times.Once);
        result.Methods.ShouldHaveSingleItem().Name.ShouldBe("Method");
        methodExtractorMock.Verify(e => e.ExtractMethods(classDecl, defaultVisibility), Times.Once);
    }

    [Fact]
    public void Analyze_ShouldThrowArgumentExceptionForNonClassDeclaration()
    {
        // Arrange
        var sourceCode = "public struct TestStruct { }";
        var structDecl = SyntaxHelper<StructDeclarationSyntax>.GetMemberDeclaration(sourceCode);

        var analyzer = new ClassAnalyzer(
            Mock.Of<IFieldExtractor>(), 
            Mock.Of<IPropertyExtractor>(), 
            Mock.Of<IMethodExtractor>());

        // Act & Assert
        Should.Throw<ArgumentException>(() => analyzer.Analyze(structDecl))
            .Message.ShouldContain("Member must be a ClassDeclarationSyntax");
    }
}
