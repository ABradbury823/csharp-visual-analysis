using Analyzer.Extractors;
using Analyzer.Models;
using Analyzer.Test.DataClasses;
using Analyzer.Test.Utility;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Shouldly;

namespace Analyzer.Test.Extractors;

public class PropertyExtractorTests
{
    private readonly PropertyExtractor _extractor;

    public PropertyExtractorTests()
    {
        _extractor = new PropertyExtractor();
    }

    [Fact]
    public void ExtractProperties_ReturnsCorrectNumberOfProperties()
    {
        // Arrange
        var classDecl = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(PropertyDataClass.SamplePropertyCode);
        var defaultVisibility = SyntaxHelper<ClassDeclarationSyntax>.DefaultVisibility;

        // Act
        var properties = _extractor.ExtractProperties(classDecl, defaultVisibility);

        // Assert
        properties.Count.ShouldBe(classDecl.Members.OfType<PropertyDeclarationSyntax>().Count());
    }

    [Theory]
    [ClassData(typeof(PropertyDataClass))]
    public void ExtractProperties_ReturnsCorrectPropertyData(int index, PropertyData expected)
    {
        // Arrange
        var classDecl = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(PropertyDataClass.SamplePropertyCode);
        var defaultVisibility = SyntaxHelper<ClassDeclarationSyntax>.DefaultVisibility;

        // Act
        var properties = _extractor.ExtractProperties(classDecl, defaultVisibility);

        // Assert
        properties[index].Name.ShouldBe(expected.Name);
        properties[index].Type.ShouldBe(expected.Type);
        properties[index].Visibility.ShouldBe(expected.Visibility);
        properties[index].Accessors.ShouldBe(expected.Accessors);
        properties[index].IsStatic.ShouldBe(expected.IsStatic);
        properties[index].DefaultValue.ShouldBe(expected.DefaultValue);
    }

    [Fact]
    public void ExtractProperties_ReturnsEmptyList_WhenNoProperties()
    {
        // Arrange
        const string classCode = @"
            public class SampleClass
            {
                int Field;
                int AnotherField;

                void Method() { }
            }";
        var classDecl = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(classCode);
        var defaultVisibility = SyntaxHelper<ClassDeclarationSyntax>.DefaultVisibility;

        // Act
        var properties = _extractor.ExtractProperties(classDecl, defaultVisibility);

        // Assert
        properties.ShouldBeEmpty();
    }
}
