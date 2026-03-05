using Analyzer.Models;
using System.Threading.Tasks;

namespace CSharpVisualizerExtension.Services;

public interface IProjectAnalyzerService
{
    AnalysisResult AnalyzeCode(string sourceCode);

    Task<AnalysisResult> AnalyzeFileAsync(string filePath);

    Task<AnalysisResult> AnalyzeDirectoryAsync(string directoryPath);

    bool ValidateSourceCode(string sourceCode);
}
