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
    private readonly Mock<ITypeAnalyzer<ClassData>> _classAnalyzerMock;
    private readonly Mock<ITypeAnalyzer<StructData>> _structAnalyzerMock;
    private readonly Mock<ITypeAnalyzer<InterfaceData>> _interfaceAnalyzerMock;
    private readonly Mock<ITypeAnalyzer<EnumData>> _enumAnalyzerMock;

    private readonly SyntaxAnalyzer _syntaxAnalyzer;

    public SyntaxAnalyzerTests()
    {
        _classAnalyzerMock = new Mock<ITypeAnalyzer<ClassData>>();
        _structAnalyzerMock = new Mock<ITypeAnalyzer<StructData>>();
        _interfaceAnalyzerMock = new Mock<ITypeAnalyzer<InterfaceData>>();
        _enumAnalyzerMock = new Mock<ITypeAnalyzer<EnumData>>();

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
            _enumAnalyzerMock.Object);
    }

    [Fact]
    public void AnalyzeCode_ShouldCallAnalyzers()
    {
        // Act
        var result = _syntaxAnalyzer.AnalyzeCode(SyntaxAnalyzerDataClass.SampleCode);

        // Assert
        result.ShouldNotBeNull();
        _classAnalyzerMock.Verify(ca => ca.CanHandle(It.IsAny<MemberDeclarationSyntax>()), Times.AtLeastOnce);
        _classAnalyzerMock.Verify(ca => ca.Analyze(It.IsAny<ClassDeclarationSyntax>()), Times.Once);

        _structAnalyzerMock.Verify(sa => sa.CanHandle(It.IsAny<MemberDeclarationSyntax>()), Times.AtLeastOnce);
        _structAnalyzerMock.Verify(sa => sa.Analyze(It.IsAny<StructDeclarationSyntax>()), Times.Once);

        _interfaceAnalyzerMock.Verify(ia => ia.CanHandle(It.IsAny<MemberDeclarationSyntax>()), Times.AtLeastOnce);
        _interfaceAnalyzerMock.Verify(ia => ia.Analyze(It.IsAny<InterfaceDeclarationSyntax>()), Times.Once);
        
        _enumAnalyzerMock.Verify(ea => ea.CanHandle(It.IsAny<MemberDeclarationSyntax>()), Times.AtLeastOnce);
        _enumAnalyzerMock.Verify(ea => ea.Analyze(It.IsAny<EnumDeclarationSyntax>()), Times.Once);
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
        _classAnalyzerMock.Verify(ca => ca.CanHandle(It.IsAny<MemberDeclarationSyntax>()), Times.AtLeastOnce);
        _classAnalyzerMock.Verify(ca => ca.Analyze(It.IsAny<ClassDeclarationSyntax>()), Times.Never);

        _structAnalyzerMock.Verify(sa => sa.CanHandle(It.IsAny<MemberDeclarationSyntax>()), Times.AtLeastOnce);
        _structAnalyzerMock.Verify(sa => sa.Analyze(It.IsAny<StructDeclarationSyntax>()), Times.Never);

        _interfaceAnalyzerMock.Verify(ia => ia.CanHandle(It.IsAny<MemberDeclarationSyntax>()), Times.AtLeastOnce);
        _interfaceAnalyzerMock.Verify(ia => ia.Analyze(It.IsAny<InterfaceDeclarationSyntax>()), Times.Never);

        _enumAnalyzerMock.Verify(ea => ea.CanHandle(It.IsAny<MemberDeclarationSyntax>()), Times.AtLeastOnce);
        _enumAnalyzerMock.Verify(ea => ea.Analyze(It.IsAny<EnumDeclarationSyntax>()), Times.Never);
    }
}
