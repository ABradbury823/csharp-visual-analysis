using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Text;

namespace Analyzer;

public class SyntaxAnalyzerService
{
    public string AnalyzeCode(string sourceCode)
    {
        var output = new StringBuilder();
        
        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = tree.GetCompilationUnitRoot();

        // Analyze the syntax tree
        output.AppendLine($"The tree is a {root.Kind()} node.");
        output.AppendLine($"The tree has {root.Members.Count} elements in it.");
        output.AppendLine($"The tree has {root.Usings.Count} using directives. They are: ");
        foreach (var u in root.Usings)
        {
            output.AppendLine($"\t{u.Name}");
        }

        // Query for the namespace declaration
        var namespaceDeclaration = root.DescendantNodes()
            .OfType<BaseNamespaceDeclarationSyntax>()
            .FirstOrDefault();

        if (namespaceDeclaration == null)
        {
            output.AppendLine("No namespace found!");
            return output.ToString();
        }

        output.AppendLine($"The first namespace is {namespaceDeclaration.Kind()}.");
        output.AppendLine($"There are {namespaceDeclaration.Members.Count} members declared in this namespace.");
        output.AppendLine($"The first member is {namespaceDeclaration.Members[0].Kind()}");

        // Query for the first class
        var firstClass = root.DescendantNodes()
            .OfType<ClassDeclarationSyntax>()
            .FirstOrDefault();

        if (firstClass == null)
        {
            output.AppendLine("No class found!");
            return output.ToString();
        }

        output.AppendLine($"The first class is {firstClass.Identifier}");
        output.AppendLine($"There are {firstClass.Members.Count} members declared in the {firstClass.Identifier} class.");

        // Analyze DisplayInfo method
        var methodDeclaration = root.DescendantNodes()
            .OfType<MethodDeclarationSyntax>()
            .FirstOrDefault(m => m.Identifier.ValueText == "DisplayInfo");
            
        if (methodDeclaration != null)
        {
            output.AppendLine($"The return type of the {methodDeclaration.Identifier} method is {methodDeclaration.ReturnType}.");
            output.AppendLine($"The method has {methodDeclaration.ParameterList.Parameters.Count} parameters.");
            
            foreach (var item in methodDeclaration.ParameterList.Parameters)
            {
                output.AppendLine($"The type of the {item.Identifier} parameter is {item.Type}.");
            }

            output.AppendLine($"The body text of the {methodDeclaration.Identifier} method follows:");
            output.AppendLine(methodDeclaration.Body?.ToFullString() ?? "No body");
        }

        return output.ToString();
    }
}