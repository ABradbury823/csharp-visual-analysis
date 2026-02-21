using Analyzer.Extractors;
using Microsoft.CodeAnalysis.CSharp;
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

    private static EnumDeclarationSyntax GetEnumDeclaration(string sourceCode)
    {
        var tree = CSharpSyntaxTree.ParseText(sourceCode, 
            cancellationToken: TestContext.Current.CancellationToken);
        var root = tree.GetRoot();
        return root.DescendantNodes().OfType<EnumDeclarationSyntax>().First();
    }

    [Fact]
    public void ExtractEnumMembers_ReturnsCorrectNumberOfMembers()
    {
        // Arrange
        var enumDecl = GetEnumDeclaration(SampleEnumCode);

        // Act
        var members = _extractor.ExtractEnumMembers(enumDecl);

        // Assert
        members.Count.ShouldBe(3);
    }

    [Fact]
    public void ExtractEnumMembers_ReturnsCorrectMemberNamesAndValues()
    {
        // Arrange
        var enumDecl = GetEnumDeclaration(SampleEnumCode);

        // Act
        var members = _extractor.ExtractEnumMembers(enumDecl);

        // Assert
        members[0].Name.ShouldBe("FirstValue");
        members[0].Value.ShouldBeNull();
        members[1].Name.ShouldBe("SecondValue");
        members[1].Value.ShouldBe("2");
        members[2].Name.ShouldBe("ThirdValue");
        members[2].Value.ShouldBeNull();
    }

    [Fact]
    public void ExtractEnumMembers_ReturnsEmptyList_WhenNoMembers()
    {
        // Arrange
        const string emptyEnumCode = @"
            public enum EmptyEnum
            {
            }";
        var enumDecl = GetEnumDeclaration(emptyEnumCode);

        // Act
        var members = _extractor.ExtractEnumMembers(enumDecl);

        // Assert
        members.Count.ShouldBe(0);
    }
}
