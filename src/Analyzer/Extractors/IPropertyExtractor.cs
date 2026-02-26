using Analyzer.Models;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Analyzer.Extractors;

public interface IPropertyExtractor
{
    List<PropertyData> ExtractProperties(TypeDeclarationSyntax typeDecl, Visibility defaultVisibility);
}
