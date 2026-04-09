using Analyzer.Analyzers;
using Analyzer.Analyzers.Relationships;
using Analyzer.Analyzers.Types;
using Analyzer.Models;
using Analyzer.Test.DataClasses;
using Analyzer.Test.Utility;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Moq;
using Shouldly;

namespace Analyzer.Test.Analyzers;

public class SyntaxAnalyzerTests
{
    private readonly Mock<ITypeAnalyzer<ClassData>> _classAnalyzerMock;
    private readonly Mock<ITypeAnalyzer<StructData>> _structAnalyzerMock;
    private readonly Mock<ITypeAnalyzer<InterfaceData>> _interfaceAnalyzerMock;
    private readonly Mock<ITypeAnalyzer<EnumData>> _enumAnalyzerMock;
    private readonly Mock<IRelationshipResolver> _relationshipResolverMock;

    private readonly SyntaxAnalyzer _syntaxAnalyzer;

    public SyntaxAnalyzerTests()
    {
        _classAnalyzerMock = new Mock<ITypeAnalyzer<ClassData>>();
        _structAnalyzerMock = new Mock<ITypeAnalyzer<StructData>>();
        _interfaceAnalyzerMock = new Mock<ITypeAnalyzer<InterfaceData>>();
        _enumAnalyzerMock = new Mock<ITypeAnalyzer<EnumData>>();
        _relationshipResolverMock = new Mock<IRelationshipResolver>();

        _classAnalyzerMock
            .Setup(ca => ca.CanHandle(It.IsAny<MemberDeclarationSyntax>()))
            .Returns((MemberDeclarationSyntax member) => member is ClassDeclarationSyntax);
        _classAnalyzerMock
            .Setup(ca => ca.Analyze(It.IsAny<MemberDeclarationSyntax>()))
            .Returns(It.IsAny<ClassData>);

        _structAnalyzerMock
            .Setup(sa => sa.CanHandle(It.IsAny<MemberDeclarationSyntax>()))
            .Returns((MemberDeclarationSyntax member) => member is StructDeclarationSyntax);
        _structAnalyzerMock
            .Setup(sa => sa.Analyze(It.IsAny<MemberDeclarationSyntax>()))
            .Returns(It.IsAny<StructData>);

        _interfaceAnalyzerMock
            .Setup(ia => ia.CanHandle(It.IsAny<MemberDeclarationSyntax>()))
            .Returns((MemberDeclarationSyntax member) => member is InterfaceDeclarationSyntax);
        _interfaceAnalyzerMock
            .Setup(ia => ia.Analyze(It.IsAny<MemberDeclarationSyntax>()))
            .Returns(It.IsAny<InterfaceData>);

        _enumAnalyzerMock
            .Setup(ea => ea.CanHandle(It.IsAny<MemberDeclarationSyntax>()))
            .Returns((MemberDeclarationSyntax member) => member is EnumDeclarationSyntax);
        _enumAnalyzerMock
            .Setup(ea => ea.Analyze(It.IsAny<MemberDeclarationSyntax>()))
            .Returns(It.IsAny<EnumData>);

        _syntaxAnalyzer = new SyntaxAnalyzer(
            _classAnalyzerMock.Object,
            _structAnalyzerMock.Object,
            _interfaceAnalyzerMock.Object,
            _enumAnalyzerMock.Object,
            _relationshipResolverMock.Object);
    }

    [Fact]
    public void AnalyzeCode_ShouldCallAnalyzers()
    {
        // Act
        var result = _syntaxAnalyzer.AnalyzeCode(SyntaxAnalyzerDataClass.SampleCode);

        // Assert
        result.ShouldNotBeNull();
        SyntaxHelper<ClassDeclarationSyntax>.VerifyElementAnalysisExecution(_classAnalyzerMock, shouldAnalyze: true);
        SyntaxHelper<StructDeclarationSyntax>.VerifyElementAnalysisExecution(_structAnalyzerMock, shouldAnalyze: true);
        SyntaxHelper<InterfaceDeclarationSyntax>.VerifyElementAnalysisExecution(_interfaceAnalyzerMock, shouldAnalyze: true);
        SyntaxHelper<EnumDeclarationSyntax>.VerifyElementAnalysisExecution(_enumAnalyzerMock, shouldAnalyze: true);
    }

    [Fact]
    public void AnalyzeCode_DoesNotCallAnalyzers_WhenNoTypes()
    {
        // Arrange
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
        var result = _syntaxAnalyzer.AnalyzeCode(codeWithNoTypes);

        // Assert
        result.ShouldNotBeNull();
        SyntaxHelper<ClassDeclarationSyntax>.VerifyElementAnalysisExecution(_classAnalyzerMock, shouldAnalyze: false);
        SyntaxHelper<StructDeclarationSyntax>.VerifyElementAnalysisExecution(_structAnalyzerMock, shouldAnalyze: false);
        SyntaxHelper<InterfaceDeclarationSyntax>.VerifyElementAnalysisExecution(_interfaceAnalyzerMock, shouldAnalyze: false);
        SyntaxHelper<EnumDeclarationSyntax>.VerifyElementAnalysisExecution(_enumAnalyzerMock, shouldAnalyze: false);
    }
}