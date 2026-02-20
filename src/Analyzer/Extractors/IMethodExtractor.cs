using Analyzer.Models;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Analyzer.Extractors;

public interface IMethodExtractor
{
    List<MethodData> ExtractMethods(TypeDeclarationSyntax typeDecl, Visibility defaultVisibility);
}
