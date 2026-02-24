using Analyzer.Analyzers;
using Analyzer.Extractors;
using Analyzer.Models;
using Analyzer.Test.DataClasses;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Moq;
using Shouldly;

namespace Analyzer.Test.Analyzers;

public class SyntaxAnalyzerTests
{
    [Fact]
    public void AnalyzeCode_ShouldReturnExpectedNumberOfMembers()
    {
        // Arrange
        var fieldExtractor = new FieldExtractor();
        var propertyExtractor = new PropertyExtractor();
        var methodExtractor = new MethodExtractor();
        var enumMemberExtractor = new EnumMemberExtractor();

        var classAnalyzer = new ClassAnalyzer(fieldExtractor, propertyExtractor, methodExtractor);
        var structAnalyzer= new StructAnalyzer(fieldExtractor, propertyExtractor, methodExtractor);
        var interfaceAnalyzer = new InterfaceAnalyzer(propertyExtractor, methodExtractor);
        var enumAnalyzer = new EnumAnalyzer(enumMemberExtractor);

        var syntaxAnalyzer = new SyntaxAnalyzer(
            classAnalyzer,
            structAnalyzer,
            interfaceAnalyzer,
            enumAnalyzer);

        // Act
        var result = syntaxAnalyzer.AnalyzeCode(SyntaxAnalyzerDataClass.SampleCode);

        // Assert
        result.ShouldNotBeNull();
        result.Classes.Count.ShouldBe(1);
        result.Structs.Count.ShouldBe(1);
        result.Interfaces.Count.ShouldBe(1);
        result.Enums.Count.ShouldBe(1);
    }

    [Fact]
    public void AnalyzeCode_ReturnsEmptyResult_WhenNoTypes()
    {
        // Arrange
        var fieldExtractor = new FieldExtractor();
        var propertyExtractor = new PropertyExtractor();
        var methodExtractor = new MethodExtractor();
        var enumMemberExtractor = new EnumMemberExtractor();
        var classAnalyzer = new ClassAnalyzer(fieldExtractor, propertyExtractor, methodExtractor);
        var structAnalyzer= new StructAnalyzer(fieldExtractor, propertyExtractor, methodExtractor);
        var interfaceAnalyzer = new InterfaceAnalyzer(propertyExtractor, methodExtractor);
        var enumAnalyzer = new EnumAnalyzer(enumMemberExtractor);
        var syntaxAnalyzer = new SyntaxAnalyzer(
            classAnalyzer,
            structAnalyzer,
            interfaceAnalyzer,
            enumAnalyzer);
        const string codeWithNoTypes = @"
            using System;
            namespace SampleNamespace
            {
                public void SampleMethod()
                {
                    Console.WriteLine(""Hello, World!"");
                }
            }";

        // Act
        var result = syntaxAnalyzer.AnalyzeCode(codeWithNoTypes);

        // Assert
        result.ShouldNotBeNull();
        result.Classes.Count.ShouldBe(0);
        result.Structs.Count.ShouldBe(0);
        result.Interfaces.Count.ShouldBe(0);
        result.Enums.Count.ShouldBe(0);
    }
}
