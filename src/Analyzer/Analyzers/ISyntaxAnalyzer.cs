using Analyzer.Models;

namespace Analyzer.Analyzers;

public interface ISyntaxAnalyzer
{
    AnalysisResult AnalyzeCode(string sourceCode);

    List<RelationshipData> ResolveRelationships(AnalysisResult result);
}