using Analyzer.Analyzers;
using Analyzer.Models;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace CSharpVisualizerExtension.Services
{
    internal class ProjectAnalyzerService(ISyntaxAnalyzer syntaxAnalyzer)
    {

        private readonly ISyntaxAnalyzer _syntaxAnalyzer = syntaxAnalyzer;

        // TODO: refactor to return AnalysisResult

        /// <summary>
        /// Analyzes the specified C# source code and extracts information about the classes it contains.
        /// </summary>
        /// <param name="sourceCode">The C# source code to analyze. Cannot be null or empty.</param>
        /// <returns>A list of ClassData objects representing the classes found in the source code. The list is empty if no
        /// classes are found.</returns>
        public List<ClassData> AnalyzeCode(string sourceCode)
        {
            return _syntaxAnalyzer.AnalyzeCode(sourceCode).Classes;
        }

        /// <summary>
        /// Analyzes the specified C# source file and returns a list of class data extracted from its contents.
        /// </summary>
        /// <param name="filePath">The full path to the C# source file to analyze. The file must exist and be accessible.</param>
        /// <returns>A list of ClassData objects representing the classes found in the specified file. The list is empty if no
        /// classes are found.</returns>
        /// <exception cref="FileNotFoundException">Thrown if the file specified by filePath does not exist.</exception>
        public async Task<List<ClassData>> AnalyzeFileAsync(string filePath)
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
        public async Task<List<ClassData>> AnalyzeDirectoryAsync(string directoryPath)
        {
            if(!Directory.Exists(directoryPath))
            {
                throw new DirectoryNotFoundException($"The directory '{directoryPath}' does not exist.");
            }

            var classData = new List<ClassData>();
            var csFiles = Directory.GetFiles(directoryPath, "*.cs", SearchOption.AllDirectories);

            foreach(var file in csFiles)
            {
                var fileClassData = await AnalyzeFileAsync(file);
                classData.AddRange(fileClassData);
            }

            return classData;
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
