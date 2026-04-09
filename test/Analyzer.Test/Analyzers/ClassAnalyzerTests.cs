using Analyzer.Analyzers.Types;
using Analyzer.Extractors;
using Analyzer.Models;
using Analyzer.Test.DataClasses;
using Analyzer.Test.Utility;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Moq;
using Shouldly;

namespace Analyzer.Test.Analyzers;

public class ClassAnalyzerTests
{
    private ClassAnalyzer _analyzer;

    public ClassAnalyzerTests()
    {
        _analyzer = new ClassAnalyzer(
            Mock.Of<IFieldExtractor>(),
            Mock.Of<IPropertyExtractor>(),
            Mock.Of<IMethodExtractor>());
    }

    [Fact]
    public void CanHandle_ShouldReturnTrueForClassDeclaration()
    {
        // Arrange
        var classDecl = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(ClassDataClass.EmptyClassSource);

        // Act
        var result = _analyzer.CanHandle(classDecl);

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void CanHandle_ShouldReturnFalseForNonClassDeclaration()
    {
        // Arrange
        var structDecl = SyntaxHelper<StructDeclarationSyntax>.GetMemberDeclaration(StructDataClass.EmptyStructSource);

        // Act
        var result = _analyzer.CanHandle(structDecl);

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void Analyze_ShouldExtractClassData()
    {
        // Arrange
        var classDecl = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(ClassDataClass.SampleClassSource);
        var defaultVisibility = ClassDataClass.DefaultClassMemberVisibility;

        var fieldExtractorMock = new Mock<IFieldExtractor>();
        fieldExtractorMock.Setup(e => e.ExtractFields(It.IsAny<ClassDeclarationSyntax>(), It.IsAny<Visibility>()))
            .Returns([new FieldData { Name = "_field" }]);
        var propertyExtractorMock = new Mock<IPropertyExtractor>();
        propertyExtractorMock.Setup(e => e.ExtractProperties(It.IsAny<ClassDeclarationSyntax>(), It.IsAny<Visibility>()))
            .Returns([new PropertyData { Name = "Property" }]);
        var methodExtractorMock = new Mock<IMethodExtractor>();
        methodExtractorMock.Setup(e => e.ExtractMethods(It.IsAny<ClassDeclarationSyntax>(), It.IsAny<Visibility>()))
            .Returns([new MethodData { Name = "Method" }]);
        _analyzer = new ClassAnalyzer(
            fieldExtractorMock.Object,
            propertyExtractorMock.Object,
            methodExtractorMock.Object);

        // Act
        var result = _analyzer.Analyze(classDecl);

        // Assert
        result.Name.ShouldBe(ClassDataClass.TestClassName);
        fieldExtractorMock.Verify(e => e.ExtractFields(classDecl, defaultVisibility), Times.Once);
        propertyExtractorMock.Verify(e => e.ExtractProperties(classDecl, defaultVisibility), Times.Once);
        methodExtractorMock.Verify(e => e.ExtractMethods(classDecl, defaultVisibility), Times.Once);
    }

    [Fact]
    public void Analyze_ShouldExtractNamespace()
    {
        // Arrange
        var classDecl = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(ClassDataClass.NamespacedClassSource);
        
        // Act
        var result = _analyzer.Analyze(classDecl);

        // Assert
        result.Namespace.ShouldBe(TypeDataClass.TestNamespace);
        result.FullyQualifiedName.ShouldBe($"{TypeDataClass.TestNamespace}.{ClassDataClass.TestClassName}");
    }

    [Fact]
    public void Analyze_ShouldReturnEmptyNamespace_WhenClassIsInGlobalNamespace()
    {
        // Arrange
        var classDecl = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(ClassDataClass.EmptyClassSource);
        
        // Act
        var result = _analyzer.Analyze(classDecl);

        // Assert
        result.Namespace.ShouldBeEmpty();
        result.FullyQualifiedName.ShouldBe(ClassDataClass.TestClassName);
    }

    [Fact]
    public void Analyze_ShouldExtractBaseClass_WhenClassInheritsFromClass()
    {
        // Arrange
        var classDecl = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(ClassDataClass.InheritedClassSource);

        // Act
        var result = _analyzer.Analyze(classDecl);

        // Assert
        result.BaseTypes.ShouldHaveSingleItem();
        result.BaseTypes.ShouldContain(TypeDataClass.TestBaseClass);
    }

    [Fact]
    public void Analyze_ShouldExtractBaseInterface_WhenClassImplementsInterface()
    {
        // Arrange
        var classDecl = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(ClassDataClass.ImplementedClassSource);

        // Act
        var result = _analyzer.Analyze(classDecl);

        // Assert
        result.BaseTypes.ShouldHaveSingleItem();
        result.BaseTypes.ShouldContain(TypeDataClass.TestInterface);
    }

    [Fact]
    public void Analyze_ShouldExtractAllBaseTypes_WhenClassInheritsAndImplements()
    {
        // Arrange
        var classDecl = SyntaxHelper<ClassDeclarationSyntax>.GetMemberDeclaration(ClassDataClass.InheritedAndImplementedClassSource);

        // Act
        var result = _analyzer.Analyze(classDecl);

        // Assert
        result.BaseTypes.Count.ShouldBe(3);
        result.BaseTypes.ShouldContain(TypeDataClass.TestBaseClass);
        result.BaseTypes.ShouldContain(TypeDataClass.TestInterface);
        result.BaseTypes.ShouldContain(TypeDataClass.TestSecondInterface);
    }

    [Fact]
    public void Analyze_ShouldThrowArgumentExceptionForNonClassDeclaration()
    {
        // Arrange
        var structDecl = SyntaxHelper<StructDeclarationSyntax>.GetMemberDeclaration(StructDataClass.EmptyStructSource);

        // Act & Assert
        Should.Throw<ArgumentException>(() => _analyzer.Analyze(structDecl));
    }
}