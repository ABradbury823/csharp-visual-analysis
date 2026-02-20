using Analyzer.Extractors;
using Analyzer.Models;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Shouldly;

namespace Analyzer.Test.Extractors;

public class MemberExtractorTests
{

    private readonly ClassDeclarationSyntax _classDecl;

    public MemberExtractorTests()
    {
        var sourceCode = @"
namespace TestNamespace
{
    public class TestClass
    {
        public int PublicField;
        private string _privateField = ""default"";
        protected static readonly double ProtectedStaticReadonlyField = 3.14;
        internal const bool InternalConstField = true;
        string NoAccessModifierField;
    }
}
";
        var syntaxTree = CSharpSyntaxTree.ParseText(sourceCode);
        _classDecl = syntaxTree.GetRoot()
            .DescendantNodes()
            .OfType<ClassDeclarationSyntax>()
            .First();
    }

    public static TheoryData<int, FieldData> FieldTestCases => new()
    {
        {   
            0, new FieldData
            {
                Name = "PublicField",
                Type = "int",
                Visibility = Visibility.Public,
                IsStatic = false,
                IsReadOnly = false,
                IsConstant = false,
                DefaultValue = null
            }
        },
        {
            1, new FieldData
            {
                Name = "_privateField",
                Type = "string",
                Visibility = Visibility.Private,
                IsStatic = false,
                IsReadOnly = false,
                IsConstant = false,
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
                IsConstant = false,
                DefaultValue = "3.14"
            }
        },
        {
            3, new FieldData
            {
                Name = "InternalConstField",
                Type = "bool",
                Visibility = Visibility.Internal,
                IsStatic = false,
                IsReadOnly = false,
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
                IsStatic = false,
                IsReadOnly = false,
                IsConstant = false,
                DefaultValue = null
            }
        }
    };

    [Fact]
    public void ExtractFields_ReturnsCorrectNumberOfFields()
    {
        // Act
        var fields = MemberExtractor.ExtractFields(_classDecl);

        // Assert
        fields.Count.ShouldBe(5);
    }


    [Theory]
    [MemberData(nameof(FieldTestCases))]
    public void ExtractFields_ReturnsExpectedFieldData(int index, FieldData expected)
    {
        // Act
        var fields = MemberExtractor.ExtractFields(_classDecl);

        fields[index].ShouldBe(expected);
    }
}
