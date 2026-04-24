using Analyzer.Analyzers;
using Analyzer.Models;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace CSharpVisualizerExtension.Services
{
    public class ProjectAnalyzerService(ISyntaxAnalyzer syntaxAnalyzer) : IProjectAnalyzerService
    {

        private readonly ISyntaxAnalyzer _syntaxAnalyzer = syntaxAnalyzer;

        /// <summary>
        /// Analyzes the specified C# source code and extracts information about the elements it contains.
        /// </summary>
        /// <param name="sourceCode">The C# source code to analyze. Cannot be null or empty.</param>
        /// <returns>An AnalysisResult object containing information about the elements found in the source code. The result is empty if no
        /// elements are found.</returns>
        public AnalysisResult AnalyzeCode(string sourceCode)
        {
            return _syntaxAnalyzer.AnalyzeCode(sourceCode);
        }

        /// <summary>
        /// Analyzes the specified C# source file and returns a list of class data extracted from its contents.
        /// </summary>
        /// <param name="filePath">The full path to the C# source file to analyze. The file must exist and be accessible.</param>
        /// <returns>A list of ClassData objects representing the classes found in the specified file. The list is empty if no
        /// classes are found.</returns>
        /// <exception cref="FileNotFoundException">Thrown if the file specified by filePath does not exist.</exception>
        public async Task<AnalysisResult> AnalyzeFileAsync(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"The file '{filePath}' does not exist.");
            }

            var sourceCode = await Task.Run(() => File.ReadAllText(filePath));
            return AnalyzeCode(sourceCode);
        }

        /// <summary>
        /// Asynchronously analyzes all C# source files in the specified directory and its subdirectories, returning
        /// information about the classes found.
        /// </summary>
        /// <param name="directoryPath">The full path to the directory to analyze. The directory must exist and contain one or more C# (.cs) files.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a list of ClassData objects
        /// describing the classes found in all C# files within the directory and its subdirectories. The list will be
        /// empty if no classes are found.</returns>
        /// <exception cref="DirectoryNotFoundException">Thrown if the directory specified by directoryPath does not exist.</exception>
        public async Task<AnalysisResult> AnalyzeDirectoryAsync(string directoryPath)
        {
            if (!Directory.Exists(directoryPath))
            {
                throw new DirectoryNotFoundException($"The directory '{directoryPath}' does not exist.");
            }

            var projectAnalysisResult = new AnalysisResult();
            var csFiles = Directory.GetFiles(directoryPath, "*.cs", SearchOption.AllDirectories)
                .Where(f => !f.Contains("\\bin\\") && !f.Contains("\\obj\\"));

            foreach (var file in csFiles)
            {
                var fileAnalysisResult = await AnalyzeFileAsync(file);
                projectAnalysisResult.Classes.AddRange(fileAnalysisResult.Classes);
                projectAnalysisResult.Structs.AddRange(fileAnalysisResult.Structs);
                projectAnalysisResult.Interfaces.AddRange(fileAnalysisResult.Interfaces);
                projectAnalysisResult.Enums.AddRange(fileAnalysisResult.Enums);
            }

            projectAnalysisResult.Relationships = _syntaxAnalyzer.ResolveRelationships(projectAnalysisResult);

            return projectAnalysisResult;
        }

        /// <summary>
        /// Validates that the provided source code is not empty.
        /// </summary>
        /// <param name="sourceCode">The source code to validate.</param>
        /// <returns>True if valid, false otherwise.</returns>
        public bool ValidateSourceCode(string sourceCode)
        {
            return !string.IsNullOrWhiteSpace(sourceCode);
        }
    }
}