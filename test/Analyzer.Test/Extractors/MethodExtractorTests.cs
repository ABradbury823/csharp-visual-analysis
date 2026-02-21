using Analyzer.Extractors;
using Analyzer.Models;
using Analyzer.Test.Utility;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Shouldly;

namespace Analyzer.Test.Extractors;

public class MethodExtractorTests
{
    private readonly MethodExtractor _extractor;

    private const string SampleMethodCode = @"
        public class SampleClass
        {
            public virtual int PublicVirutalMethod() => 0;
            public static void StaticMethod() { }
            private string PrivateMethod(int param) => ""private"";
            protected override void ProtectedOverrideMethod() { }
            internal abstract void InternalAbstractMethod();
            void NoAccessModifierMethod(int defaultValue = 0) { }
            public void MethodWithParams(params string[] args, int anotherParam = 0) { }
            private void MethodWithRefAndOut(ref int refParam, out string outParam) { outParam = ""out""; }
        }";

    public MethodExtractorTests()
    {
        _extractor = new MethodExtractor();
    }

    public static TheoryData<int, MethodData> MethodTestCases => new()
    {
        {
            0, new MethodData
            {
                Name = "PublicVirutalMethod",
                ReturnType = "int",
                Visibility = Visibility.Public,
                IsStatic = false,
                IsVirtual = true,
                IsAbstract = false,
                Parameters =
                [
                    // no parameters
                ]
            }
        },
        {
            1, new MethodData
            {
                Name = "StaticMethod",
                ReturnType = "void",
                Visibility = Visibility.Public,
                IsStatic = true,
                IsVirtual = false,
                IsAbstract = false,
                Parameters =
                [
                    // no parameters
                ]
            }
        },
        {
            2, new MethodData
            {
                Name = "PrivateMethod",
                ReturnType = "string",
                Visibility = Visibility.Private,
                Parameters =
                [
                    new ParameterData
                    {
                        Name = "param",
                        Type = "int"
                    }
                ],
            }
        },
        {
            3, new MethodData
            {
                Name = "ProtectedOverrideMethod",
                ReturnType = "void",
                Visibility = Visibility.Protected,
                IsOverride = true,
                Parameters =
                [
                    // no parameters
                ]
            }
        },
        {
            4, new MethodData
            {
                Name = "InternalAbstractMethod",
                ReturnType = "void",
                Visibility = Visibility.Internal,
                IsAbstract = true,
                Parameters =
                [
                    // no parameters
                ]
            }
        },
        {
            5, new MethodData
            {
                Name = "NoAccessModifierMethod",
                ReturnType = "void",
                Visibility = Visibility.Private, // default accessibility for class members is private
                Parameters =
                [
                    new ParameterData
                    {
                        Name = "defaultValue",
                        Type = "int",
                        DefaultValue = "0",
                        IsOptional = true
                    }
                ]
            }
        },
        {
            6, new MethodData
            {
                Name = "MethodWithParams",
                ReturnType = "void",
                Visibility = Visibility.Public,
                IsStatic = false,
                IsVirtual = false,
                IsAbstract = false,
                Parameters =
                [
                    new ParameterData
                    {
                        Name = "args",
                        Type = "string[]"
                    },
                    new ParameterData
                    {
                        Name = "anotherParam",
                        Type = "int",
                        DefaultValue = "0",
                        IsOptional = true
                    }
                ]
            }
        },
        {
            7, new MethodData
            {
                Name = "MethodWithRefAndOut",
                ReturnType = "void",
                Visibility = Visibility.Private,
                IsStatic = false,
                IsVirtual = false,
                IsAbstract = false,
                Parameters =
                [
                    new ParameterData
                    {
                        Name = "refParam",
                        Type = "int",
                        IsRef = true
                    },
                    new ParameterData
                    {
                        Name = "outParam",
                        Type = "string",
                        IsOut = true
                    }
                ]
            }
        }
    };

    [Fact]
    public void ExtractMethods_ReturnsCorrectNumberOfMethods()
    {
        // Arrange
        var classDecl = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(SampleMethodCode);
        var defaultVisibility = SyntaxHelper<ClassDeclarationSyntax>.DefaultVisibility;

        // Act
        var methods = _extractor.ExtractMethods(classDecl, defaultVisibility);

        // Assert
        methods.Count.ShouldBe(classDecl.Members.OfType<MethodDeclarationSyntax>().Count());
    }

    [Theory]
    [MemberData(nameof(MethodTestCases))]
    public void ExtractMethods_ReturnsCorrectMethodData(int index, MethodData expected)
    {
        // Arrange
        var classDecl = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(SampleMethodCode);
        var defaultVisibility = SyntaxHelper<ClassDeclarationSyntax>.DefaultVisibility;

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
        const string structCode = @"
            public struct SampleStruct
            {
                int Field;
                int AnotherField;

                int Property { get; set; }
                
            }";
        var structDecl = SyntaxHelper<StructDeclarationSyntax>.GetMemberDeclaration(structCode);
        var defaultVisibility = SyntaxHelper<StructDeclarationSyntax>.DefaultVisibility;

        // Act
        var methods = _extractor.ExtractMethods(structDecl, defaultVisibility);

        // Assert
        methods.ShouldBeEmpty();
    }
}
