using Analyzer.Analyzers;
using Analyzer.Extractors;
using Analyzer.Models;
using Analyzer.Test.DataClasses;
using Analyzer.Test.Utility;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Moq;
using Shouldly;

namespace Analyzer.Test.Analyzers;

public class ClassAnalyzerTests
{
    private ClassAnalyzer _analyzer;

    public ClassAnalyzerTests()
    {
        _analyzer = new ClassAnalyzer(
            Mock.Of<IFieldExtractor>(), 
            Mock.Of<IPropertyExtractor>(), 
            Mock.Of<IMethodExtractor>());
    }

    [Fact]
    public void CanHandle_ShouldReturnTrueForClassDeclaration()
    {
        // Arrange
        var classDecl = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(ClassDataClass.Instance.EmptySource);

        // Act
        var result = _analyzer.CanHandle(classDecl);

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void CanHandle_ShouldReturnFalseForNonClassDeclaration()
    {
        // Arrange
        var structDecl = SyntaxHelper<StructDeclarationSyntax>.GetMemberDeclaration(StructDataClass.Instance.EmptySource);

        // Act
        var result = _analyzer.CanHandle(structDecl);

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void Analyze_ShouldExtractClassData()
    {
        // Arrange
        var classDecl = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(ClassDataClass.Instance.SampleSource);
        var defaultVisibility = ClassDataClass.Instance.DefaultVisibility;

        var fieldExtractorMock = new Mock<IFieldExtractor>();
        fieldExtractorMock.Setup(e => e.ExtractFields(It.IsAny<ClassDeclarationSyntax>(), It.IsAny<Visibility>()))
            .Returns([ new FieldData { Name = "_field" } ]);
        var propertyExtractorMock = new Mock<IPropertyExtractor>();
        propertyExtractorMock.Setup(e => e.ExtractProperties(It.IsAny<ClassDeclarationSyntax>(), It.IsAny<Visibility>()))
            .Returns([ new PropertyData { Name = "Property" } ]);
        var methodExtractorMock = new Mock<IMethodExtractor>();
        methodExtractorMock.Setup(e => e.ExtractMethods(It.IsAny<ClassDeclarationSyntax>(), It.IsAny<Visibility>()))
            .Returns([ new MethodData { Name = "Method" } ]);
        _analyzer = new ClassAnalyzer(
            fieldExtractorMock.Object, 
            propertyExtractorMock.Object, 
            methodExtractorMock.Object);

        // Act
        var result = _analyzer.Analyze(classDecl);

        // Assert
        result.Name.ShouldBe(ClassDataClass.Instance.TypeName);
        fieldExtractorMock.Verify(e => e.ExtractFields(classDecl, defaultVisibility), Times.Once);
        propertyExtractorMock.Verify(e => e.ExtractProperties(classDecl, defaultVisibility), Times.Once);
        methodExtractorMock.Verify(e => e.ExtractMethods(classDecl, defaultVisibility), Times.Once);
    }

    [Fact]
    public void Analyze_ShouldThrowArgumentExceptionForNonClassDeclaration()
    {
        // Arrange
        var structDecl = SyntaxHelper<StructDeclarationSyntax>.GetMemberDeclaration(StructDataClass.Instance.EmptySource);

        // Act & Assert
        Should.Throw<ArgumentException>(() => _analyzer.Analyze(structDecl));
    }
}
