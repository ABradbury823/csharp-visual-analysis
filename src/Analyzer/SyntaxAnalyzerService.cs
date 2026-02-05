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

        // Get all classes in the code
        var classes = root.DescendantNodes()
            .OfType<ClassDeclarationSyntax>()
            .ToList();

        if (!classes.Any())
        {
            output.AppendLine("No classes found!");
            return output.ToString();
        }

        // Generate UML-style diagram for each class
        foreach (var classDecl in classes)
        {
            output.AppendLine(GenerateClassDiagram(classDecl));
            output.AppendLine();
        }

        return output.ToString();
    }

    private string GenerateClassDiagram(ClassDeclarationSyntax classDecl)
    {
        var diagram = new StringBuilder();
        var className = classDecl.Identifier.Text;
        
        // Calculate box width based on content
        int maxWidth = className.Length + 4;
        
        // Get all members to calculate max width
        var fields = classDecl.Members.OfType<FieldDeclarationSyntax>().ToList();
        var properties = classDecl.Members.OfType<PropertyDeclarationSyntax>().ToList();
        var methods = classDecl.Members.OfType<MethodDeclarationSyntax>().ToList();
        
        // Calculate max width from all members
        foreach (var field in fields)
        {
            foreach (var variable in field.Declaration.Variables)
            {
                string fieldStr = $"{GetVisibilitySymbol(field.Modifiers)} {variable.Identifier.Text} : {field.Declaration.Type}";
                maxWidth = Math.Max(maxWidth, fieldStr.Length + 2);
            }
        }
        
        foreach (var prop in properties)
        {
            string propStr = $"{GetVisibilitySymbol(prop.Modifiers)} {prop.Identifier.Text} : {prop.Type}";
            maxWidth = Math.Max(maxWidth, propStr.Length + 2);
        }
        
        foreach (var method in methods)
        {
            string methodStr = FormatMethod(method);
            maxWidth = Math.Max(maxWidth, methodStr.Length + 2);
        }
        
        // Limit max width for readability
        maxWidth = Math.Min(maxWidth, 80);
        
        // Top border
        diagram.AppendLine("+" + new string('-', maxWidth) + "+");
        
        // Class name (centered)
        diagram.AppendLine("|" + CenterText(className, maxWidth) + "|");
        
        // Separator after class name
        diagram.AppendLine("+" + new string('-', maxWidth) + "+");
        
        // Fields section
        if (fields.Any())
        {
            foreach (var field in fields)
            {
                foreach (var variable in field.Declaration.Variables)
                {
                    string fieldStr = $"{GetVisibilitySymbol(field.Modifiers)} {variable.Identifier.Text} : {field.Declaration.Type}";
                    if (field.Modifiers.Any(m => m.Text == "static"))
                        fieldStr += " {static}";
                    if (field.Modifiers.Any(m => m.Text == "const"))
                        fieldStr += " {const}";
                    if (field.Modifiers.Any(m => m.Text == "readonly"))
                        fieldStr += " {readonly}";
                        
                    diagram.AppendLine("| " + PadRight(fieldStr, maxWidth - 1) + "|");
                }
            }
        }
        
        // Properties section
        if (properties.Any())
        {
            foreach (var prop in properties)
            {
                string propStr = $"{GetVisibilitySymbol(prop.Modifiers)} {prop.Identifier.Text} : {prop.Type}";
                if (prop.Modifiers.Any(m => m.Text == "static"))
                    propStr += " {static}";
                    
                diagram.AppendLine("| " + PadRight(propStr, maxWidth - 1) + "|");
            }
        }
        
        // Separator before methods
        if (methods.Any() && (fields.Any() || properties.Any()))
        {
            diagram.AppendLine("+" + new string('-', maxWidth) + "+");
        }
        
        // Methods section
        if (methods.Any())
        {
            foreach (var method in methods)
            {
                string methodStr = FormatMethod(method);
                diagram.AppendLine("| " + PadRight(methodStr, maxWidth - 1) + "|");
            }
        }
        
        // Bottom border
        diagram.AppendLine("+" + new string('-', maxWidth) + "+");
        
        return diagram.ToString();
    }

    private string GetVisibilitySymbol(SyntaxTokenList modifiers)
    {
        if (modifiers.Any(m => m.Text == "public"))
            return "+";
        if (modifiers.Any(m => m.Text == "private"))
            return "-";
        if (modifiers.Any(m => m.Text == "protected"))
            return "#";
        if (modifiers.Any(m => m.Text == "internal"))
            return "~";
        
        return "-"; // default to private
    }

    private string FormatMethod(MethodDeclarationSyntax method)
    {
        var sb = new StringBuilder();
        sb.Append(GetVisibilitySymbol(method.Modifiers));
        sb.Append(' ');
        sb.Append(method.Identifier.Text);
        sb.Append('(');
        
        var parameters = method.ParameterList.Parameters;
        for (int i = 0; i < parameters.Count; i++)
        {
            var param = parameters[i];
            sb.Append(param.Identifier.Text);
            sb.Append(" : ");
            sb.Append(param.Type);
            
            // Include default value if present
            if (param.Default != null)
            {
                sb.Append(" = ");
                sb.Append(param.Default.Value);
            }
            
            if (i < parameters.Count - 1)
                sb.Append(", ");
        }
        
        sb.Append(") : ");
        sb.Append(method.ReturnType);
        
        if (method.Modifiers.Any(m => m.Text == "static"))
            sb.Append(" {static}");
        
        return sb.ToString();
    }

    private string CenterText(string text, int width)
    {
        int padding = width - text.Length;
        int leftPadding = padding / 2;
        int rightPadding = padding - leftPadding;
        
        return new string(' ', leftPadding) + text + new string(' ', rightPadding);
    }

    private string PadRight(string text, int width)
    {
        if (text.Length >= width)
            return text.Substring(0, width);
        
        return text + new string(' ', width - text.Length);
    }
}