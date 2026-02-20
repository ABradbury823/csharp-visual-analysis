using Analyzer.Models;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Analyzer.Extractors;

public interface IEnumMemberExtractor
{
    List<EnumMemberData> ExtractEnumMembers(EnumDeclarationSyntax enumDecl);
}
