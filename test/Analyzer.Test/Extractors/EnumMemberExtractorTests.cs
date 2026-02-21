using Analyzer.Extractors;
using Analyzer.Models;
using Analyzer.Test.Utility;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Shouldly;

namespace Analyzer.Test.Extractors;

public class EnumMemberExtractorTests
{
    private readonly EnumMemberExtractor _extractor;

    private const string SampleEnumCode = @"
        public enum SampleEnum
        {
            FirstValue,
            SecondValue = 2,
            ThirdValue
        }";

    public EnumMemberExtractorTests()
    {
        _extractor = new EnumMemberExtractor();
    }

    public static TheoryData<int, EnumMemberData> EnumMemberTestCases => new()
    {
        {
            0, new EnumMemberData
            {
                Name = "FirstValue",
                Value = null
            }
        },
        {
            1, new EnumMemberData
            {
                Name = "SecondValue",
                Value = "2"
            }
        },
        {
            2, new EnumMemberData
            {
                Name = "ThirdValue",
                Value = null
            }
        }
    };

    [Fact]
    public void ExtractEnumMembers_ReturnsCorrectNumberOfMembers()
    {
        // Arrange
        var enumDecl = SyntaxHelper<EnumDeclarationSyntax>.GetMemberDeclaration(SampleEnumCode);

        // Act
        var members = _extractor.ExtractEnumMembers(enumDecl);

        // Assert
        members.Count.ShouldBe(enumDecl.Members.Count);
    }

    [Theory]
    [MemberData(nameof(EnumMemberTestCases))]
    public void ExtractEnumMembers_ReturnsCorrectMemberNamesAndValues(int index, EnumMemberData expected)
    {
        // Arrange
        var enumDecl = SyntaxHelper<EnumDeclarationSyntax>.GetMemberDeclaration(SampleEnumCode);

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
