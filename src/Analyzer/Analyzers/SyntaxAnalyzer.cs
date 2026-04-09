using Analyzer.Analyzers.Relationships;
using Analyzer.Analyzers.Types;
using Analyzer.Extractors;
using Analyzer.Models;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Analyzer.Analyzers;

public class SyntaxAnalyzer(
    ITypeAnalyzer<ClassData> classAnalyzer,
    ITypeAnalyzer<StructData> structAnalyzer,
    ITypeAnalyzer<InterfaceData> interfaceAnalyzer,
    ITypeAnalyzer<EnumData> enumAnalyzer,
    IRelationshipResolver relationshipResolver) : ISyntaxAnalyzer
{
    private readonly ITypeAnalyzer<ClassData> _classAnalyzer = classAnalyzer;
    private readonly ITypeAnalyzer<StructData> _structAnalyzer = structAnalyzer;
    private readonly ITypeAnalyzer<InterfaceData> _interfaceAnalyzer = interfaceAnalyzer;
    private readonly ITypeAnalyzer<EnumData> _enumAnalyzer = enumAnalyzer;
    private readonly IRelationshipResolver _relationshipResolver = relationshipResolver;

    /// <summary>
    /// Parses C# source code and extracts classes, structs, interfaces, and enums using Roslyn syntax trees.
    /// </summary>
    /// <param name="sourceCode">The C# source code to analyze.</param>
    /// <returns>An AnalysisResult containing the extracted types from the source code.
    /// This does not include resolved relationships, which must be resolved separately using the ResolveRelationships method once all desired files are analyzed.</returns>
    public AnalysisResult AnalyzeCode(string sourceCode)
    {
        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = tree.GetCompilationUnitRoot();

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

    /// <summary>
    /// Resolve the relationships between the types in the given AnalysisResult. 
    /// This should be called after all desired files have been analyzed and their results combined, as relationships may span multiple files.
    /// </summary>
    /// <param name="result">The AnalysisResult containing the types for which to resolve relationships.</param>
    public List<RelationshipData> ResolveRelationships(AnalysisResult result)
    {
        return _relationshipResolver.ResolveRelationships(result);
    }
}