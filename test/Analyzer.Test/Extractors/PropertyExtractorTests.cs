using Analyzer.Extractors;
using Analyzer.Models;
using Analyzer.Test.Utility;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Shouldly;

namespace Analyzer.Test.Extractors;

public class PropertyExtractorTests
{
    private readonly PropertyExtractor _extractor;

    private const string SamplePropertyCode = @"
        public class SampleClass
        {
            public int PublicProperty { get; set; }
            private string PrivateProperty { get; }
            protected static double ProtectedStaticProperty { get; private set; }
            internal bool InternalProperty { get; init; }
            string NoAccessModifierProperty { get; set; } = ""default"";
            int ExpressionBodiedProperty => 42;
        }";

    public PropertyExtractorTests()
    {
        _extractor = new PropertyExtractor();
    }

    // TODO: Extract theory data to separate clas and use ClassData attribute to load it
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
    public void ExtractProperties_ReturnsCorrectNumberOfProperties()
    {
        // Arrange
        var classDecl = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(SamplePropertyCode);
        var defaultVisibility = SyntaxHelper<ClassDeclarationSyntax>.DefaultVisibility;

        // Act
        var properties = _extractor.ExtractProperties(classDecl, defaultVisibility);

        // Assert
        properties.Count.ShouldBe(classDecl.Members.OfType<PropertyDeclarationSyntax>().Count());
    }

    [Theory]
    [MemberData(nameof(PropertyTestCases))]
    public void ExtractProperties_ReturnsCorrectPropertyData(int index, PropertyData expected)
    {
        // Arrange
        var classDecl = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(SamplePropertyCode);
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

                int Property { get; set; }
                
            }";
        var classDecl = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(classCode);
        var defaultVisibility = SyntaxHelper<ClassDeclarationSyntax>.DefaultVisibility;

        // Act
        var properties = _extractor.ExtractProperties(classDecl, defaultVisibility);

        // Assert
        properties.ShouldBeEmpty();
    }
}
