using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Analyzer.Extractors.Common;

public static class NamespaceExtractor
{
    public static string ExtractNamespace(MemberDeclarationSyntax typeDeclaration)
    {
        // File-scoped namespace (C# 10 and later)
        var fileScopedNamespace = typeDeclaration.Ancestors()
            .OfType<FileScopedNamespaceDeclarationSyntax>()
            .FirstOrDefault();

        if (fileScopedNamespace != null)
        {
            return fileScopedNamespace.Name.ToString();
        }

        // Block-scoped namespace: namespace My.Namespace { ... }

        var blockScopedNamespace = typeDeclaration.Ancestors()
            .OfType<NamespaceDeclarationSyntax>()
            .FirstOrDefault();

        if (blockScopedNamespace != null) {
            // recursively check for block-scoped namespaces, as there may be multiple nested namespaces
            return GetBlockScopedNamespace(blockScopedNamespace);
        }

        return string.Empty;
    }

    private static string GetBlockScopedNamespace(NamespaceDeclarationSyntax namespaceDeclaration)
    {
        var parentNamespace = namespaceDeclaration.Ancestors()
            .OfType<NamespaceDeclarationSyntax>()
            .FirstOrDefault();
        if (parentNamespace != null)
        {
            return $"{GetBlockScopedNamespace(parentNamespace)}.{namespaceDeclaration.Name}";
        }
        return namespaceDeclaration.Name.ToString();
    }
}