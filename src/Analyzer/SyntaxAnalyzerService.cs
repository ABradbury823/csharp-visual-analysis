using Analyzer.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Text;
using System.Linq;
using Analyzer.Extractors;

namespace Analyzer;

public class SyntaxAnalyzerService
{
    /// <summary>
    /// Analyzes the specified C# source code and extracts class diagrams representing each class definition found.
    /// </summary>
    /// <param name="sourceCode">The C# source code to analyze. Cannot be null or empty.</param>
    /// <returns>A list of <see cref="ClassData"/> objects, each representing a class found in the source code. The list is
    /// empty if no classes are present.</returns>
    public static List<ClassData> AnalyzeCode(string sourceCode)
    {   
        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = tree.GetCompilationUnitRoot();

        // Get all classes in the code
        var classes = root.DescendantNodes()
            .OfType<ClassDeclarationSyntax>()
            .ToList();

        var classDiagrams = new List<ClassData>();

        foreach (var classDecl in classes)
        {
            classDiagrams.Add(new ClassData
            {
                Name = classDecl.Identifier.Text,
                Fields = MemberExtractor.ExtractFields(classDecl),
                Properties = MemberExtractor.ExtractProperties(classDecl),
                Methods = MemberExtractor.ExtractMethods(classDecl)
            });
        }

        return classDiagrams;
    }    
}