using Analyzer.Analyzers;
using Analyzer.Extractors;
using Analyzer.Models;
using Analyzer.Test.DataClasses;
using Analyzer.Test.Utility;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Moq;
using Shouldly;

namespace Analyzer.Test.Analyzers;

public class InterfaceAnalyzerTests
{
    private InterfaceAnalyzer _analyzer;

    public InterfaceAnalyzerTests()
    {
        _analyzer = new InterfaceAnalyzer( 
            Mock.Of<IPropertyExtractor>(), 
            Mock.Of<IMethodExtractor>());
    }

    [Fact]
    public void CanHandle_ShouldReturnTrueForInterfaceDeclaration()
    {
        // Arrange
        var interfaceDecl = SyntaxHelper<InterfaceDeclarationSyntax>.GetMemberDeclaration(InterfaceDataClass.Instance.EmptySource);

        // Act
        var result = _analyzer.CanHandle(interfaceDecl);

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void CanHandle_ShouldReturnFalseForNonInterfaceDeclaration()
    {
        // Arrange
        var structDecl = SyntaxHelper<StructDeclarationSyntax>.GetMemberDeclaration(StructDataClass.Instance.EmptySource);

        // Act
        var result = _analyzer.CanHandle(structDecl);

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void Analyze_ShouldExtractInterfaceData()
    {
        // Arrange
        var interfaceDecl = SyntaxHelper<InterfaceDeclarationSyntax>.GetMemberDeclaration(InterfaceDataClass.Instance.SampleSource);
        var defaultVisibility = InterfaceDataClass.Instance.DefaultVisibility;

        var propertyExtractorMock = new Mock<IPropertyExtractor>();
        propertyExtractorMock.Setup(e => e.ExtractProperties(It.IsAny<InterfaceDeclarationSyntax>(), It.IsAny<Visibility>()))
            .Returns([ new PropertyData { Name = "Property" } ]);
        var methodExtractorMock = new Mock<IMethodExtractor>();
        methodExtractorMock.Setup(e => e.ExtractMethods(It.IsAny<InterfaceDeclarationSyntax>(), It.IsAny<Visibility>()))
            .Returns([ new MethodData { Name = "Method" } ]);
        _analyzer = new InterfaceAnalyzer(
            propertyExtractorMock.Object, 
            methodExtractorMock.Object);

        // Act
        var result = _analyzer.Analyze(interfaceDecl);

        // Assert
        result.Name.ShouldBe(InterfaceDataClass.Instance.TypeName);
        propertyExtractorMock.Verify(e => e.ExtractProperties(interfaceDecl, defaultVisibility), Times.Once);
        methodExtractorMock.Verify(e => e.ExtractMethods(interfaceDecl, defaultVisibility), Times.Once);
    }

    [Fact]
    public void Analyze_ShouldThrowArgumentExceptionForNonInterfaceDeclaration()
    {
        // Arrange
        var structDecl = SyntaxHelper<StructDeclarationSyntax>.GetMemberDeclaration(StructDataClass.Instance.EmptySource);

        // Act & Assert
        Should.Throw<ArgumentException>(() => _analyzer.Analyze(structDecl));
    }
}
