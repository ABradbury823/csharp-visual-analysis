using Analyzer.Analyzers;
using Analyzer.Extractors;
using Analyzer.Models;
using Analyzer.Test.DataClasses;
using Analyzer.Test.Utility;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Moq;
using Shouldly;

namespace Analyzer.Test.Analyzers;

public class EnumAnalyzerTests
{
    private EnumAnalyzer _analyzer;

    public EnumAnalyzerTests()
    {
        _analyzer = new EnumAnalyzer(Mock.Of<IEnumMemberExtractor>());
    }

    [Fact]
    public void CanHandle_ShouldReturnTrueForEnumDeclaration()
    {
        // Arrange
        var enumDecl = SyntaxHelper<EnumDeclarationSyntax>.GetMemberDeclaration(EnumDataClass.Instance.EmptySource);

        // Act
        var result = _analyzer.CanHandle(enumDecl);

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void CanHandle_ShouldReturnFalseForNonEnumDeclaration()
    {
        // Arrange
        var structDecl = SyntaxHelper<StructDeclarationSyntax>.GetMemberDeclaration(StructDataClass.Instance.SampleSource);

        // Act
        var result = _analyzer.CanHandle(structDecl);

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void Analyze_ShouldExtractEnumData()
    {
        // Arrange
        var enumDecl = SyntaxHelper<EnumDeclarationSyntax>.GetMemberDeclaration(EnumDataClass.Instance.SampleSource);

        var enumMemberExtractorMock = new Mock<IEnumMemberExtractor>();
        enumMemberExtractorMock.Setup(e => e.ExtractEnumMembers(It.IsAny<EnumDeclarationSyntax>()))
            .Returns([ new EnumMemberData { Name = "FirstValue" }, new EnumMemberData { Name = "SecondValue" } ]);
        _analyzer = new EnumAnalyzer(enumMemberExtractorMock.Object);

        // Act
        var result = _analyzer.Analyze(enumDecl);

        // Assert
        result.Name.ShouldBe(EnumDataClass.Instance.TypeName);
        enumMemberExtractorMock.Verify(e => e.ExtractEnumMembers(enumDecl), Times.Once);
    }

    [Fact]
    public void Analyze_ShouldThrowArgumentExceptionForNonEnumDeclaration()
    {
        // Arrange
        var structDecl = SyntaxHelper<StructDeclarationSyntax>.GetMemberDeclaration(StructDataClass.Instance.EmptySource);

        // Act & Assert
        Should.Throw<ArgumentException>(() => _analyzer.Analyze(structDecl));
    }
}
