using Analyzer.Models;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Analyzer.Extractors;

public class MethodExtractor() : IMethodExtractor
{
    /// <summary>
    /// Extracts all method declarations from the specified type declaration syntax node.
    /// </summary>
    /// <param name="typeDecl">The type declaration syntax node from which to extract method information. Cannot be null.</param>
    /// <param name="defaultVisibility">The default visibility to use for methods that do not explicitly specify one.</param>
    /// <returns>A list of Method objects representing each method declared in the specified type. The list will be empty if the
    /// type contains no methods.</returns>
    public List<MethodData> ExtractMethods(TypeDeclarationSyntax typeDecl, Visibility defaultVisibility)
    {
        var methods = new List<MethodData>();
        var methodDeclarations = typeDecl.Members.OfType<MethodDeclarationSyntax>();

        foreach (var methodDecl in methodDeclarations)
        {
            methods.Add(new MethodData
            {
                Name = methodDecl.Identifier.Text,
                ReturnType = methodDecl.ReturnType.ToString(),
                Parameters = methodDecl.ParameterList.Parameters.Select(param => new ParameterData
                {
                    Name = param.Identifier.Text,
                    Type = param.Type?.ToString(),
                    DefaultValue = param.Default?.Value.ToString(),
                    IsOptional = param.Default != null,
                    IsRef = param.Modifiers.Any(m => m.Text == "ref"),
                    IsOut = param.Modifiers.Any(m => m.Text == "out")
                }).ToList(),
                Visibility = VisibilityExtractor.GetVisibilitySymbol(methodDecl.Modifiers, defaultVisibility),
                IsStatic = methodDecl.Modifiers.Any(m => m.Text == "static"),
                IsAbstract = methodDecl.Modifiers.Any(m => m.Text == "abstract"),
                IsVirtual = methodDecl.Modifiers.Any(m => m.Text == "virtual"),
                IsOverride = methodDecl.Modifiers.Any(m => m.Text == "override")
            });
        }

        return methods;
    }
}
