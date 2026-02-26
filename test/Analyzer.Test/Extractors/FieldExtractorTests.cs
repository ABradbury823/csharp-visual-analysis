using Analyzer.Extractors;
using Analyzer.Models;
using Analyzer.Test.DataClasses;
using Analyzer.Test.Utility;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Shouldly;

namespace Analyzer.Test.Extractors;

public class FieldExtractorTests
{
    private readonly FieldExtractor _extractor;

    public FieldExtractorTests()
    {
        _extractor = new FieldExtractor();
    }

    [Fact]
    public void ExtractFields_ReturnsCorrectNumberOfFields()
    {
        // Arrange
        var classDecl = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(FieldDataClass.SampleFieldCode);
        var defaultVisibility = SyntaxHelper<ClassDeclarationSyntax>.DefaultVisibility;

        // Act
        var fields = _extractor.ExtractFields(classDecl, defaultVisibility);

        // Assert
        fields.Count.ShouldBe(classDecl.Members.OfType<FieldDeclarationSyntax>().Count());
    }

    [Theory]
    [ClassData(typeof(FieldDataClass))]
    public void ExtractFields_ReturnsCorrectFieldData(int index, FieldData expected)
    {
        // Arrange
        var classDecl = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(FieldDataClass.SampleFieldCode);
        var defaultVisibility = SyntaxHelper<ClassDeclarationSyntax>.DefaultVisibility;

        // Act
        var fields = _extractor.ExtractFields(classDecl, defaultVisibility);

        // Assert
        fields[index].ShouldBe(expected);
    }

    [Fact]
    public void ExtractFields_ReturnsEmptyList_WhenNoFields()
    {
        // Arrange
        const string interfaceCode = @"
            public interface IInterface
            {
                int Property { get; set; }
                void Method();
            }";
        var interfaceDecl = SyntaxHelper<InterfaceDeclarationSyntax>.GetMemberDeclaration(interfaceCode);
        var defaultVisibility = SyntaxHelper<InterfaceDeclarationSyntax>.DefaultVisibility;

        // Act
        var fields = _extractor.ExtractFields(interfaceDecl, defaultVisibility);

        // Assert
        fields.ShouldBeEmpty();
    }
}
