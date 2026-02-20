using Analyzer.Models;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Analyzer.Analyzers;

public class SyntaxAnalyzer(
    ITypeAnalyzer<ClassData> classAnalyzer,
    ITypeAnalyzer<StructData> structAnalyzer,
    ITypeAnalyzer<InterfaceData> interfaceAnalyzer,
    ITypeAnalyzer<EnumData> enumAnalyzer) : ISyntaxAnalyzer
{
    private readonly ITypeAnalyzer<ClassData> _classAnalyzer = classAnalyzer;
    private readonly ITypeAnalyzer<StructData> _structAnalyzer = structAnalyzer;
    private readonly ITypeAnalyzer<InterfaceData> _interfaceAnalyzer = interfaceAnalyzer;
    private readonly ITypeAnalyzer<EnumData> _enumAnalyzer = enumAnalyzer;

    /// <summary>
    /// Analyzes the specified C# source code and extracts class diagrams representing each class definition found.
    /// </summary>
    /// <param name="sourceCode">The C# source code to analyze. Cannot be null or empty.</param>
    /// <returns>A list of <see cref="ClassData"/> objects, each representing a class found in the source code. The list is
    /// empty if no classes are present.</returns>
    public AnalysisResult AnalyzeCode(string sourceCode)
    {   
        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = tree.GetCompilationUnitRoot();

        // Get all classes in the code
        // MAKE SURE THIS ACTUALLY RETIREVES THE RIGHT ELEMENTS OF THE FILE
        var members = root.DescendantNodes()
            .OfType<MemberDeclarationSyntax>()
            .ToList();

        var result = new AnalysisResult();

        foreach (var member in members)
        {
            if (_classAnalyzer.CanHandle(member))
                result.Classes.Add(_classAnalyzer.Analyze(member));
            else if (_structAnalyzer.CanHandle(member))
                result.Structs.Add(_structAnalyzer.Analyze(member));
            else if (_interfaceAnalyzer.CanHandle(member))
                result.Interfaces.Add(_interfaceAnalyzer.Analyze(member));
            else if (_enumAnalyzer.CanHandle(member))
                result.Enums.Add(_enumAnalyzer.Analyze(member));
        }

        return result;
    }    
}