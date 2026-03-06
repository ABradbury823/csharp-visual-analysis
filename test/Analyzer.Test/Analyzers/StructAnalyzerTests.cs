using Analyzer.Analyzers;
using Analyzer.Extractors;
using Analyzer.Models;
using Analyzer.Test.DataClasses;
using Analyzer.Test.Utility;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Moq;
using Shouldly;

namespace Analyzer.Test.Analyzers;

public class StructAnalyzerTests
{
    private StructAnalyzer _analyzer;

    public StructAnalyzerTests()
    {
        _analyzer = new StructAnalyzer(
            Mock.Of<IFieldExtractor>(), 
            Mock.Of<IPropertyExtractor>(), 
            Mock.Of<IMethodExtractor>());
    }

    [Fact]
    public void CanHandle_ShouldReturnTrueForStructDeclaration()
    {
        // Arrange
        var structDecl = SyntaxHelper<StructDeclarationSyntax>.GetMemberDeclaration(StructDataClass.Instance.EmptySource);

        // Act
        var result = _analyzer.CanHandle(structDecl);

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void CanHandle_ShouldReturnFalseForNonStructDeclaration()
    {
        // Arrange
        var classDecl = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(ClassDataClass.Instance.EmptySource);

        // Act
        var result = _analyzer.CanHandle(classDecl);

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void Analyze_ShouldExtractStructData()
    {
        // Arrange
        var structDecl = SyntaxHelper<StructDeclarationSyntax>.GetMemberDeclaration(StructDataClass.Instance.SampleSource);
        var defaultVisibility = StructDataClass.Instance.DefaultVisibility;

        var fieldExtractorMock = new Mock<IFieldExtractor>();
        fieldExtractorMock.Setup(e => e.ExtractFields(It.IsAny<StructDeclarationSyntax>(), It.IsAny<Visibility>()))
            .Returns([ new FieldData { Name = "_field" } ]);
        var propertyExtractorMock = new Mock<IPropertyExtractor>();
        propertyExtractorMock.Setup(e => e.ExtractProperties(It.IsAny<StructDeclarationSyntax>(), It.IsAny<Visibility>()))
            .Returns([ new PropertyData { Name = "Property" } ]);
        var methodExtractorMock = new Mock<IMethodExtractor>();
        methodExtractorMock.Setup(e => e.ExtractMethods(It.IsAny<StructDeclarationSyntax>(), It.IsAny<Visibility>()))
            .Returns([ new MethodData { Name = "Method" } ]);
        _analyzer = new StructAnalyzer(
            fieldExtractorMock.Object, 
            propertyExtractorMock.Object, 
            methodExtractorMock.Object);

        // Act
        var result = _analyzer.Analyze(structDecl);

        // Assert
        result.Name.ShouldBe(StructDataClass.Instance.TypeName);
        fieldExtractorMock.Verify(e => e.ExtractFields(structDecl, defaultVisibility), Times.Once);
        propertyExtractorMock.Verify(e => e.ExtractProperties(structDecl, defaultVisibility), Times.Once);
        methodExtractorMock.Verify(e => e.ExtractMethods(structDecl, defaultVisibility), Times.Once);
    }

    [Fact]
    public void Analyze_ShouldThrowArgumentExceptionForNonStructDeclaration()
    {
        // Arrange
        var structDecl = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(ClassDataClass.Instance.EmptySource);

        // Act & Assert
        Should.Throw<ArgumentException>(() => _analyzer.Analyze(structDecl));
    }
}
