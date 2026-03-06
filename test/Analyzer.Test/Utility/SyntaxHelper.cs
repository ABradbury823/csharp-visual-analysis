using Analyzer.Analyzers;
using Analyzer.Models;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Moq;
using System.Diagnostics.CodeAnalysis;

namespace Analyzer.Test.Utility;

[ExcludeFromCodeCoverage]
public static class SyntaxHelper<TResult> where TResult : MemberDeclarationSyntax
{
    public static Visibility DefaultVisibility { 
        get
        {
            if(typeof(TResult) == typeof(ClassDeclarationSyntax))
            {
                return Visibility.Private;
            }
            // Add more cases for other member types if needed
            return Visibility.Public;
        }
    }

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

    public static void VerifyElementAnalysisExecution<TElementData>(Mock<ITypeAnalyzer<TElementData>> analyzerMock, bool shouldAnalyze) 
    {
        Times analysisCalls = shouldAnalyze ? Times.Once() : Times.Never();

        analyzerMock.Verify(a => a.CanHandle(It.IsAny<MemberDeclarationSyntax>()), Times.AtLeastOnce);
        analyzerMock.Verify(a => a.Analyze(It.IsAny<TResult>()), analysisCalls);
    }
}
