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
        // Fields

        public int PublicField;
        private string _privateField = ""default"";
        protected static readonly double ProtectedStaticReadonlyField = 3.14;
        internal const bool InternalConstField = true;
        string NoAccessModifierField;

        // Properties

        public int PublicProperty { get; set; }
        private string PrivateProperty { get; }
        protected static double ProtectedStaticProperty { get; private set; }
        internal bool InternalProperty { get; init; }
        string NoAccessModifierProperty { get; set; } = ""default"";
        int ExpressionBodiedProperty => 42;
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

    public static TheoryData<int, PropertyData> PropertyTestCases => new()
    {
        {
            0, new PropertyData
            {
                Name = "PublicProperty",
                Type = "int",
                Visibility = Visibility.Public,
                Accessors =
                [
                    // default visibility for accessors is the same as the property if not explicitly specified
                    new() { Type = AccessorType.Get, Visibility = Visibility.Public },
                    new() { Type = AccessorType.Set, Visibility = Visibility.Public }
                ],
                DefaultValue = null
            }
        },
        {
            1, new PropertyData
            {
                Name = "PrivateProperty",
                Type = "string",
                Visibility = Visibility.Private,
                Accessors =
                [
                    new() { Type = AccessorType.Get, Visibility = Visibility.Private }
                ],
                DefaultValue = null
            }
        },
        {
            2, new PropertyData
            {
                Name = "ProtectedStaticProperty",
                Type = "double",
                Visibility = Visibility.Protected,
                IsStatic = true,
                Accessors =
                [
                    new() { Type = AccessorType.Get, Visibility = Visibility.Protected },
                    // explicitly specified accessor visibility overrides property visibility
                    new() { Type = AccessorType.Set, Visibility = Visibility.Private }
                ],
                DefaultValue = null
            }
        },
        {
            3, new PropertyData
            {
                Name = "InternalProperty",
                Type = "bool",
                Visibility = Visibility.Internal,
                Accessors =
                [
                    new() { Type = AccessorType.Get, Visibility = Visibility.Internal },
                    new() { Type = AccessorType.Init, Visibility = Visibility.Internal }
                ],
                DefaultValue = null
            }
        },
        {
            4, new PropertyData
            {
                Name = "NoAccessModifierProperty",
                Type = "string",
                Visibility = Visibility.Private, // default accessibility for class members is private
                Accessors =
                [
                    new() { Type = AccessorType.Get, Visibility = Visibility.Private },
                    new() { Type = AccessorType.Set, Visibility = Visibility.Private }
                ],
                DefaultValue = "\"default\""
            }
        },
        {
            5, new PropertyData
            {
                Name = "ExpressionBodiedProperty",
                Type = "int",
                Visibility = Visibility.Private,
                Accessors =
                [
                    // expression-bodied properties only have a getter, and it has the same visibility as the property
                    new() { Type = AccessorType.Get, Visibility = Visibility.Private }
                ],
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
        fields.Count.ShouldBe(FieldTestCases.Count);
    }


    [Theory]
    [MemberData(nameof(FieldTestCases))]
    public void ExtractFields_ReturnsExpectedFieldData(int index, FieldData expected)
    {
        // Act
        var fields = MemberExtractor.ExtractFields(_classDecl);

        fields[index].ShouldBe(expected);
    }

    [Fact]
    public void ExtractProperties_ReturnsCorrectNumberOfProperties()
    {
        // Act
        var properties = MemberExtractor.ExtractProperties(_classDecl);

        // Assert
        properties.Count.ShouldBe(PropertyTestCases.Count);
    }

    [Theory]
    [MemberData(nameof(PropertyTestCases))]
    public void ExtractProperties_ReturnsExpectedPropertyData(int index, PropertyData expected)
    {
        // Act
        var properties = MemberExtractor.ExtractProperties(_classDecl);

        // Assert
        var property = properties[index];
        property.Name.ShouldBe(expected.Name);
        property.Type.ShouldBe(expected.Type);
        property.Visibility.ShouldBe(expected.Visibility);
        property.IsStatic.ShouldBe(expected.IsStatic);
        property.DefaultValue.ShouldBe(expected.DefaultValue);
        property.Accessors.ShouldBe(expected.Accessors);
    }
}
