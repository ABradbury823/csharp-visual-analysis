using Analyzer.Models;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Analyzer.Extractors;

public interface IFieldExtractor
{
    List<FieldData> ExtractFields(TypeDeclarationSyntax typeDecl, Visibility defaultVisibility);
}
