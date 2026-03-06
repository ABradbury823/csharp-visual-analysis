using Analyzer.Extractors;
using Analyzer.Models;
using Analyzer.Test.DataClasses;
using Analyzer.Test.Utility;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Shouldly;

namespace Analyzer.Test.Extractors;

public class MethodExtractorTests
{
    private readonly MethodExtractor _extractor;

    public MethodExtractorTests()
    {
        _extractor = new MethodExtractor();
    }

    [Fact]
    public void ExtractMethods_ReturnsCorrectNumberOfMethods()
    {
        // Arrange
        var classDecl = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(MethodDataClass.SampleMethodCode);
        var defaultVisibility = ClassDataClass.DefaultClassMemberVisibility;

        // Act
        var methods = _extractor.ExtractMethods(classDecl, defaultVisibility);

        // Assert
        methods.Count.ShouldBe(classDecl.Members.OfType<MethodDeclarationSyntax>().Count());
    }

    [Theory]
    [ClassData(typeof(MethodDataClass))]
    public void ExtractMethods_ReturnsCorrectMethodData(int index, MethodData expected)
    {
        // Arrange
        var classDecl = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(MethodDataClass.SampleMethodCode);
        var defaultVisibility = ClassDataClass.DefaultClassMemberVisibility;

        // Act
        var methods = _extractor.ExtractMethods(classDecl, defaultVisibility);

        // Assert
        methods[index].Name.ShouldBe(expected.Name);
        methods[index].ReturnType.ShouldBe(expected.ReturnType);
        methods[index].Parameters.ShouldBe(expected.Parameters);
        methods[index].Visibility.ShouldBe(expected.Visibility);
        methods[index].IsStatic.ShouldBe(expected.IsStatic);
        methods[index].IsVirtual.ShouldBe(expected.IsVirtual);
        methods[index].IsAbstract.ShouldBe(expected.IsAbstract);
        methods[index].IsOverride.ShouldBe(expected.IsOverride);
    }

    [Fact]
    public void ExtractMethods_ReturnsEmptyList_WhenNoMethods()
    {
        // Arrange
        var structDecl = SyntaxHelper<StructDeclarationSyntax>.GetMemberDeclaration(StructDataClass.EmptyStructSource);
        var defaultVisibility = StructDataClass.DefaultStructMemberVisibility;

        // Act
        var methods = _extractor.ExtractMethods(structDecl, defaultVisibility);

        // Assert
        methods.ShouldBeEmpty();
    }
}
