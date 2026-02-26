using Analyzer.Analyzers;
using Analyzer.Models;
using CSharpVisualizerExtension.Services;
using Moq;
using Shouldly;

namespace CSharpVisualizerExtension.Test.Services;

public class ProjectAnalyzerServiceTests
{
    [Fact]
    public void AnalyzeCode_ShouldReturnExpectedAnalysisResult()
    {
        // Arrange
        var mockSyntaxAnalyzer = new Mock<ISyntaxAnalyzer>();
        var expectedAnalysisResult = new AnalysisResult
        {
            Classes =
            [
                new ClassData
                {
                    Name = "TestClass",
                    Fields = [],
                    Properties = [],
                    Methods = []
                }
            ]
        };
        mockSyntaxAnalyzer.Setup(sa => sa.AnalyzeCode(It.IsAny<string>())).Returns(expectedAnalysisResult);
        var projectAnalyzerService = new ProjectAnalyzerService(mockSyntaxAnalyzer.Object);
        var sourceCode = "public class TestClass { }";

        // Act
        var result = projectAnalyzerService.AnalyzeCode(sourceCode);
        
        // Assert
        result.ShouldBeSameAs(expectedAnalysisResult);
        mockSyntaxAnalyzer.Verify(sa => sa.AnalyzeCode(sourceCode), Times.Once);
    }

    [Fact]
    public async Task AnalyzeFileAsync_ThrowsException_WhenFileDoesNotExist()
    {
        // Arrange
        var mockSyntaxAnalyzer = new Mock<ISyntaxAnalyzer>();
        var projectAnalyzerService = new ProjectAnalyzerService(mockSyntaxAnalyzer.Object);
        var nonExistentFilePath = "nonexistentfile.cs";

        // Act & Assert
        await Should.ThrowAsync<FileNotFoundException>(async () =>
        {
            await projectAnalyzerService.AnalyzeFileAsync(nonExistentFilePath);
        });
        mockSyntaxAnalyzer.Verify(sa => sa.AnalyzeCode(It.IsAny<string>()), Times.Never);
    }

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
