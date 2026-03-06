using Analyzer.Extractors;
using Analyzer.Models;
using Analyzer.Test.DataClasses;
using Analyzer.Test.Utility;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Shouldly;

namespace Analyzer.Test.Extractors;

public class EnumMemberExtractorTests
{
    private readonly EnumMemberExtractor _extractor;

    public EnumMemberExtractorTests()
    {
        _extractor = new EnumMemberExtractor();
    }

    [Fact]
    public void ExtractEnumMembers_ReturnsCorrectNumberOfMembers()
    {
        // Arrange
        var enumDecl = SyntaxHelper<EnumDeclarationSyntax>.GetMemberDeclaration(EnumMemberDataClass.SampleEnumCode);

        // Act
        var members = _extractor.ExtractEnumMembers(enumDecl);

        // Assert
        members.Count.ShouldBe(enumDecl.Members.Count);
    }

    [Theory]
    [ClassData(typeof(EnumMemberDataClass))]
    public void ExtractEnumMembers_ReturnsCorrectMemberNamesAndValues(int index, EnumMemberData expected)
    {
        // Arrange
        var enumDecl = SyntaxHelper<EnumDeclarationSyntax>.GetMemberDeclaration(
            EnumMemberDataClass.SampleEnumCode);

        // Act
        var members = _extractor.ExtractEnumMembers(enumDecl);

        // Assert
        members[index].ShouldBe(expected);
    }

    [Fact]
    public void ExtractEnumMembers_ReturnsEmptyList_WhenNoMembers()
    {
        // Arrange
        const string emptyEnumCode = @"
            public enum EmptyEnum
            {
            }";
        var enumDecl = SyntaxHelper<EnumDeclarationSyntax>.GetMemberDeclaration(emptyEnumCode);

        // Act
        var members = _extractor.ExtractEnumMembers(enumDecl);

        // Assert
        members.ShouldBeEmpty();
    }
}
