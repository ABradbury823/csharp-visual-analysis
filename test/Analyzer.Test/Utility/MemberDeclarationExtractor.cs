using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Diagnostics.CodeAnalysis;

namespace Analyzer.Test.Utility;

[ExcludeFromCodeCoverage]
public static class MemberDeclarationExtractor<TResult> where TResult : MemberDeclarationSyntax
{
    /// <summary>
    /// Gets the first member declaration of type <typeparamref name="TResult"/> from the provided source code.
    /// </summary>
    /// <param name="sourceCode">The source code to parse.</param>
    /// <returns>The first member declaration of type <typeparamref name="TResult"/>.</returns>
    public static TResult GetMemberDeclaration(string sourceCode)
    {
        var tree = CSharpSyntaxTree.ParseText(sourceCode,
            cancellationToken: TestContext.Current.CancellationToken);
        var root = tree.GetRoot();
        return root.DescendantNodes().OfType<TResult>().First();
    }
}
