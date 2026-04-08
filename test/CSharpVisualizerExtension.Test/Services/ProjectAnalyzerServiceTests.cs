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
        result.Relationships.ShouldBeEmpty();
    }
    #endregion

    #region AnalyzeFileAsync
    [Fact]
    public async Task AnalyzeFileAsync_ThrowsException_WhenFileDoesNotExistAsync()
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
    public async Task AnalyzeFileAsync_ShouldReturnExpectedResultAsync(string filePath, AnalysisResult expectedResult)
    {
        // Arrange
        var fullFilePath = Path.Combine(TestDataDirectory, filePath);
        var sourceCode = File.ReadAllText(fullFilePath);
        _syntaxAnalyzerMock
            .Setup(sa => sa.AnalyzeCode(sourceCode))
            .Returns(expectedResult);
        _syntaxAnalyzerMock
            .Setup(sa => sa.ResolveRelationships(It.IsAny<AnalysisResult>()))
            .Returns(ProjectAnalyzerDataClass.Relationships);

        // Act
        var result = await _service.AnalyzeFileAsync(fullFilePath);

        // Assert
        result.ShouldBeSameAs(expectedResult);
        _syntaxAnalyzerMock.Verify(sa => sa.AnalyzeCode(sourceCode), Times.Once);
    }
    #endregion

    #region AnalyzeDirectoryAsync

    [Fact]
    public async Task AnalyzeDirectoryAsync_ThrowsDirectoryNotFoundException_WhenDirectoryDoesNotExistAsync()
    {
        // Arrange
        var nonExistentDirectoryPath = "./this/directory/does/not/exist";

        // Act & Assert
        await Should.ThrowAsync<DirectoryNotFoundException>(async () =>
        {
            await _service.AnalyzeDirectoryAsync(nonExistentDirectoryPath);
        });
        _syntaxAnalyzerMock.Verify(sa => sa.AnalyzeCode(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task AnalyzeDirectoryAsync_ShouldAnalyzeAllCsFilesIncludingSubdirectoriesAsync()
    {
        // Arrange
        _syntaxAnalyzerMock
            .Setup(sa => sa.AnalyzeCode(It.IsAny<string>()))
            .Returns(new AnalysisResult());

        // Act
        var result = await _service.AnalyzeDirectoryAsync(TestDataDirectory);

        // Assert — TestData contains SampleClass.cs, SampleEnum.cs, and SubFolder/SampleInterface.cs
        _syntaxAnalyzerMock.Verify(sa => sa.AnalyzeCode(It.IsAny<string>()), Times.Exactly(4));
    }

    [Fact]
    public async Task AnalyzeDirectoryAsync_ShouldAggregateResultsFromAllFilesAsync()
    {
        // Arrange
        var projectAnalyzerDataClass = new ProjectAnalyzerDataClass();
        var expectedResult = projectAnalyzerDataClass.ToDictionary(kv => kv.Data.Item1, kv => kv.Data.Item2);
        var classResult = expectedResult["SampleClass.cs"];
        var structResult = expectedResult["SampleStruct.cs"];
        var enumResult = expectedResult["SampleEnum.cs"];
        var interfaceResult = expectedResult["SubFolder/SampleInterface.cs"];
        var relationships = ProjectAnalyzerDataClass.Relationships;

        _syntaxAnalyzerMock
            .Setup(sa => sa.AnalyzeCode(It.Is<string>(s => s.Contains("class SampleClass"))))
            .Returns(classResult);
        _syntaxAnalyzerMock
            .Setup(sa => sa.AnalyzeCode(It.Is<string>(s => s.Contains("struct SampleStruct"))))
            .Returns(structResult);
        _syntaxAnalyzerMock
            .Setup(sa => sa.AnalyzeCode(It.Is<string>(s => s.Contains("enum SampleEnum"))))
            .Returns(enumResult);
        _syntaxAnalyzerMock
            .Setup(sa => sa.AnalyzeCode(It.Is<string>(s => s.Contains("interface ISampleInterface"))))
            .Returns(interfaceResult);
        _syntaxAnalyzerMock
            .Setup(sa => sa.ResolveRelationships(It.IsAny<AnalysisResult>()))
            .Returns(relationships);

        // Act
        var result = await _service.AnalyzeDirectoryAsync(TestDataDirectory);

        // Assert
        result.Classes.Count.ShouldBe(expectedResult.Count(kv => kv.Value.Classes.Any()));
        result.Structs.Count.ShouldBe(expectedResult.Count(kv => kv.Value.Structs.Any()));
        result.Interfaces.Count.ShouldBe(expectedResult.Count(kv => kv.Value.Interfaces.Any()));
        result.Enums.Count.ShouldBe(expectedResult.Count(kv => kv.Value.Enums.Any()));
        result.Relationships.Count.ShouldBe(relationships.Count);

        _syntaxAnalyzerMock.Verify(sa => sa.AnalyzeCode(It.Is<string>(s => s.Contains("class SampleClass"))), Times.Once);
        _syntaxAnalyzerMock.Verify(sa => sa.AnalyzeCode(It.Is<string>(s => s.Contains("struct SampleStruct"))), Times.Once);
        _syntaxAnalyzerMock.Verify(sa => sa.AnalyzeCode(It.Is<string>(s => s.Contains("enum SampleEnum"))), Times.Once);
        _syntaxAnalyzerMock.Verify(sa => sa.AnalyzeCode(It.Is<string>(s => s.Contains("interface ISampleInterface"))), Times.Once);
        _syntaxAnalyzerMock.Verify(sa => sa.ResolveRelationships(It.IsAny<AnalysisResult>()), Times.Once);
    }

    [Fact]
    public async Task AnalyzeDirectoryAsync_ShouldReturnEmptyResult_WhenNoElementsFoundAsync()
    {
        // Arrange
        _syntaxAnalyzerMock
            .Setup(sa => sa.AnalyzeCode(It.IsAny<string>()))
            .Returns(new AnalysisResult());
        _syntaxAnalyzerMock
            .Setup(sa => sa.ResolveRelationships(It.IsAny<AnalysisResult>()))
            .Returns([]);

        // Act
        var result = await _service.AnalyzeDirectoryAsync(TestDataDirectory);

        // Assert
        result.Classes.ShouldBeEmpty();
        result.Structs.ShouldBeEmpty();
        result.Interfaces.ShouldBeEmpty();
        result.Enums.ShouldBeEmpty();
        result.Relationships.ShouldBeEmpty();
    }

    #endregion

    #region ValidateSourceCode
    [Fact]
    public void ValidateSourceCode_ShouldReturnTrue_WhenSourceCodeIsNonEmpty()
    {
        // Arrange
        var validSourceCode = "public class ValidClass { }";

        // Act
        var result = _service.ValidateSourceCode(validSourceCode);

        // Assert
        result.ShouldBeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void ValidateSourceCode_ShouldReturnFalse_WhenSourceCodeIsEmpty(string? sourceCode)
    {
        // Act
        var result = _service.ValidateSourceCode(sourceCode);

        // Assert
        result.ShouldBeFalse();
    }
    #endregion
}