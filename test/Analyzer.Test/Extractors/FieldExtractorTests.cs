using Analyzer.Extractors;
using Analyzer.Models;
using Analyzer.Test.Utility;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Shouldly;

namespace Analyzer.Test.Extractors;

public class FieldExtractorTests
{
    private readonly FieldExtractor _extractor;

    private const string SampleFieldCode = @"
        public class SampleClass
        {
            public int PublicField;
            private string _privateField = ""default"";
            protected static readonly double ProtectedStaticReadonlyField = 3.14;
            internal const bool InternalConstField = true;
            string NoAccessModifierField;
        }";

    public FieldExtractorTests()
    {
        _extractor = new FieldExtractor();
    }

    public static TheoryData<int, FieldData> FieldTestCases => new()
        {
            {
                0, new FieldData
                {
                    Name = "PublicField",
                    Type = "int",
                    Visibility = Visibility.Public
                }
            },
            {
                1, new FieldData
                {
                    Name = "_privateField",
                    Type = "string",
                    Visibility = Visibility.Private,
                    DefaultValue = "\"default\""
                }
            },
            {
                2, new FieldData
                {
                    Name = "ProtectedStaticReadonlyField",
                    Type = "double",
                    Visibility = Visibility.Protected,
                    IsStatic = true,
                    IsReadOnly = true,
                    DefaultValue = "3.14"
                }
            },
            {
                3, new FieldData
                {
                    Name = "InternalConstField",
                    Type = "bool",
                    Visibility = Visibility.Internal,
                    IsConstant = true,
                    DefaultValue = "true"
                }
            },
            {
                4, new FieldData
                {
                    Name = "NoAccessModifierField",
                    Type = "string",
                    Visibility = Visibility.Private, // default accessibility for class fields is private
                }
            }
        };

    [Fact]
    public void ExtractFields_ReturnsCorrectNumberOfFields()
    {
        // Arrange
        var classDecl = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(SampleFieldCode);
        var defaultVisibility = SyntaxHelper<ClassDeclarationSyntax>.DefaultVisibility;

        // Act
        var fields = _extractor.ExtractFields(classDecl, defaultVisibility);

        // Assert
        fields.Count.ShouldBe(classDecl.Members.OfType<FieldDeclarationSyntax>().Count());
    }

    [Theory]
    [MemberData(nameof(FieldTestCases))]
    public void ExtractFields_ReturnsCorrectFieldData(int index, FieldData expected)
    {
        // Arrange
        var classDecl = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(SampleFieldCode);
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
