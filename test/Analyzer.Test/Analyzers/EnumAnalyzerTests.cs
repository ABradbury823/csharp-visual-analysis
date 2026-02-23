using Analyzer.Analyzers;
using Analyzer.Extractors;
using Analyzer.Models;
using Analyzer.Test.Utility;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Moq;
using Shouldly;

namespace Analyzer.Test.Analyzers;

public class EnumAnalyzerTests
{
    [Fact]
    public void CanHandle_ShouldReturnTrueForEnumDeclaration()
    {
        // Arrange
        var sourceCode = "public enum TestEnum { }";
        var enumDecl = SyntaxHelper<EnumDeclarationSyntax>.GetMemberDeclaration(sourceCode);
        var analyzer = new EnumAnalyzer(Mock.Of<IEnumMemberExtractor>());

        // Act
        var result = analyzer.CanHandle(enumDecl);

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void CanHandle_ShouldReturnFalseForNonEnumDeclaration()
    {
        // Arrange
        var sourceCode = "public struct TestStruct { }";
        var structDecl = SyntaxHelper<StructDeclarationSyntax>.GetMemberDeclaration(sourceCode);
        var analyzer = new EnumAnalyzer(Mock.Of<IEnumMemberExtractor>());

        // Act
        var result = analyzer.CanHandle(structDecl);

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void Analyze_ShouldExtractEnumData()
    {
        // Arrange
        var sourceCode = @"
            public enum TestEnum 
            { 
                FirstValue = 1,
                SecondValue = 2
            }";
        var enumDecl = SyntaxHelper<EnumDeclarationSyntax>.GetMemberDeclaration(sourceCode);
        var defaultVisibility = SyntaxHelper<EnumDeclarationSyntax>.DefaultVisibility;

        var enumMemberExtractorMock = new Mock<IEnumMemberExtractor>();
        enumMemberExtractorMock.Setup(e => e.ExtractEnumMembers(It.IsAny<EnumDeclarationSyntax>()))
            .Returns([ new EnumMemberData { Name = "FirstValue" }, new EnumMemberData { Name = "SecondValue" } ]);
        var analyzer = new EnumAnalyzer(enumMemberExtractorMock.Object);

        // Act
        var result = analyzer.Analyze(enumDecl);

        // Assert
        result.Name.ShouldBe("TestEnum");
        result.Members.ShouldContain(m => m.Name == "FirstValue");
        result.Members.ShouldContain(m => m.Name == "SecondValue");
        enumMemberExtractorMock.Verify(e => e.ExtractEnumMembers(enumDecl), Times.Once);
    }

    [Fact]
    public void Analyze_ShouldThrowArgumentExceptionForNonEnumDeclaration()
    {
        // Arrange
        var sourceCode = "public struct TestStruct { }";
        var structDecl = SyntaxHelper<StructDeclarationSyntax>.GetMemberDeclaration(sourceCode);

        var analyzer = new EnumAnalyzer(Mock.Of<IEnumMemberExtractor>());

        // Act & Assert
        Should.Throw<ArgumentException>(() => analyzer.Analyze(structDecl));
    }
}
