using Analyzer.Analyzers;
using Analyzer.Models;
using CSharpVisualizerExtension.Services;
using CSharpVisualizerExtension.Test.DataClasses;
using Moq;
using Shouldly;

namespace CSharpVisualizerExtension.Test.Services;

public class ProjectAnalyzerServiceTests
{
    private const string TestDataDirectory = "TestData";

    private readonly Mock<ISyntaxAnalyzer> _syntaxAnalyzerMock;
    private readonly ProjectAnalyzerService _service;

    public ProjectAnalyzerServiceTests()
    {
        _syntaxAnalyzerMock = new Mock<ISyntaxAnalyzer>();
        _service = new ProjectAnalyzerService(_syntaxAnalyzerMock.Object);
    }

    #region AnalyzeCode
    [Fact]
    public void AnalyzeCode_ShouldReturnExpectedAnalysisResult()
    {
        // Arrange
        var expectedResult = new AnalysisResult
        {
            Classes = [new ClassData { Name = "TestClass", Fields = [], Properties = [], Methods = [] }],
            Structs = [new StructData { Name = "TestStruct", Fields = [], Properties = [], Methods = [] }],
            Interfaces = [new InterfaceData { Name = "ITestInterface", Properties = [], Methods = [] }],
            Enums = [new EnumData { Name = "TestEnum", Members = [] }]
        };
        _syntaxAnalyzerMock
            .Setup(sa => sa.AnalyzeCode(It.IsAny<string>()))
            .Returns(expectedResult);
        var sourceCode = "public class TestClass { }";

        // Act
        var result = _service.AnalyzeCode(sourceCode);

        // Assert
        result.ShouldBeSameAs(expectedResult);
        _syntaxAnalyzerMock.Verify(sa => sa.AnalyzeCode(sourceCode), Times.Once);
    }

    [Fact]
    public void AnalyzeCode_ShouldReturnEmptyAnalysisResult_WhenNoElements()
    {
        // Arrange
        var emptyResult = new AnalysisResult();
        _syntaxAnalyzerMock
            .Setup(sa => sa.AnalyzeCode(It.IsAny<string>()))
            .Returns(emptyResult);

        // Act 
        var result = _service.AnalyzeCode("// no types here");

        // Assert
        result.Classes.ShouldBeEmpty();
        result.Structs.ShouldBeEmpty();
        result.Interfaces.ShouldBeEmpty();
        result.Enums.ShouldBeEmpty();
    }
    #endregion

    #region AnalyzeFileAsync
    [Fact]
    public async Task AnalyzeFileAsync_ThrowsException_WhenFileDoesNotExist()
    {
        // Arrange
        var nonExistentFilePath = "nonexistentfile.cs";

        // Act & Assert
        await Should.ThrowAsync<FileNotFoundException>(async () =>
        {
            await _service.AnalyzeFileAsync(nonExistentFilePath);
        });
        _syntaxAnalyzerMock.Verify(sa => sa.AnalyzeCode(It.IsAny<string>()), Times.Never);
    }

    [Theory]
    [ClassData(typeof(ProjectAnalyzerDataClass))]
    public async Task AnalyzeFileAsync_ShouldReturnExpectedResult(string filePath, AnalysisResult expectedResult)
    {
        // Arrange
        var fullFilePath = Path.Combine(TestDataDirectory, filePath);
        var sourceCode = File.ReadAllText(fullFilePath);
        _syntaxAnalyzerMock
            .Setup(sa => sa.AnalyzeCode(sourceCode))
            .Returns(expectedResult);

        // Act
        var result = await _service.AnalyzeFileAsync(fullFilePath);

        // Assert
        result.ShouldBeSameAs(expectedResult);
        _syntaxAnalyzerMock.Verify(sa => sa.AnalyzeCode(sourceCode), Times.Once);
    }
    #endregion

    [Fact]
    public async Task AnalyzeDirectoryAsync_ThrowsException_WhenDirectoryDoesNotExist()
    {
        // Arrange
        var mockSyntaxAnalyzer = new Mock<ISyntaxAnalyzer>();
        var projectAnalyzerService = new ProjectAnalyzerService(mockSyntaxAnalyzer.Object);
        var nonExistentDirectoryPath = "./this/directory/does/not/exist";

        // Act & Assert
        await Should.ThrowAsync<DirectoryNotFoundException>(async () =>
        {
            await projectAnalyzerService.AnalyzeDirectoryAsync(nonExistentDirectoryPath);
        });
        mockSyntaxAnalyzer.Verify(sa => sa.AnalyzeCode(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public void ValidateSourceCode_ShouldReturnTrue_WhenSourceCodeIsNonEmpty()
    {
        // Arrange
        var mockSyntaxAnalyzer = new Mock<ISyntaxAnalyzer>();
        var projectAnalyzerService = new ProjectAnalyzerService(mockSyntaxAnalyzer.Object);
        var validSourceCode = "public class ValidClass { }";

        // Act
        var result = projectAnalyzerService.ValidateSourceCode(validSourceCode);

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void ValidateSourceCode_ShouldReturnFalse_WhenSourceCodeIsEmpty()
    {
        // Arrange
        var mockSyntaxAnalyzer = new Mock<ISyntaxAnalyzer>();
        var projectAnalyzerService = new ProjectAnalyzerService(mockSyntaxAnalyzer.Object);
        var validSourceCode = "";

        // Act
        var result = projectAnalyzerService.ValidateSourceCode(validSourceCode);

        // Assert
        result.ShouldBeFalse();
    }
}
