using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Analyzer.Extractors.Common;

public static class DependencyExtractor
{
    public static List<string> ExtractBaseTypes(TypeDeclarationSyntax typeDeclaration)
    {
        var baseTypes = new List<string>();
        if (typeDeclaration.BaseList != null)
        {
            foreach (var baseType in typeDeclaration.BaseList.Types)
            {
                baseTypes.Add(baseType.Type.ToString());
            }
        }
        return baseTypes;
    }
}