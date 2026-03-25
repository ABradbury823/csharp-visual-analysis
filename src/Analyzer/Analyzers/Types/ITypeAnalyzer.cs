using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Analyzer.Analyzers.Types;

public interface ITypeAnalyzer<out TResult>
{
    /// <summary>
    /// Determines whether this analyzer can handle the given member declaration.
    /// </summary>
    /// <param name="memberDecl">The member declaration syntax node to check.</param>
    /// <returns>True if the analyzer can handle the member declaration; otherwise, false.</returns>
    bool CanHandle(MemberDeclarationSyntax memberDecl);

    /// <summary>
    /// Analyzes the member declaration and returns the extracted data.
    /// </summary>
    /// <param name="memberDecl">The member declaration syntax node to analyze.</param>
    /// <returns>The extracted data of type TResult.</returns>
    TResult Analyze(MemberDeclarationSyntax memberDecl);
}