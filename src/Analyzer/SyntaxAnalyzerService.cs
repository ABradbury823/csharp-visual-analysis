using Analyzer.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Text;
using System.Linq;

namespace Analyzer;

public class SyntaxAnalyzerService
{
    public List<ClassDiagram> AnalyzeCode(string sourceCode)
    {   
        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = tree.GetCompilationUnitRoot();

        // Get all classes in the code
        var classes = root.DescendantNodes()
            .OfType<ClassDeclarationSyntax>()
            .ToList();

        var classDiagrams = new List<ClassDiagram>();

        foreach (var classDecl in classes)
        {
            classDiagrams.Add(ExtractClassInfo(classDecl));
        }

        return classDiagrams;
    }

    private ClassDiagram ExtractClassInfo(ClassDeclarationSyntax classDecl)
    {
        return new ClassDiagram
        {
            Name = classDecl.Identifier.Text,
            Fields = ExtractFields(classDecl),
            Properties = ExtractProperties(classDecl),
            Methods = ExtractMethods(classDecl)
        };
    }

    private List<Field> ExtractFields(ClassDeclarationSyntax classDecl)
    {
        var fields = new List<Field>();
        var fieldDeclarations = classDecl.Members.OfType<FieldDeclarationSyntax>();

        foreach(var fieldDecl in fieldDeclarations)
        {
            foreach(var variable in fieldDecl.Declaration.Variables)
            {
                fields.Add(new Field
                {
                    Name = variable.Identifier.Text,
                    Type = fieldDecl.Declaration.Type.ToString(),
                    Visibility = GetVisibilitySymbol(fieldDecl.Modifiers),
                    IsStatic = fieldDecl.Modifiers.Any(m => m.Text == "static"),
                    IsConstant = fieldDecl.Modifiers.Any(m => m.Text == "const"),
                    IsReadOnly = fieldDecl.Modifiers.Any(m => m.Text == "readonly"),
                    DefaultValue = variable.Initializer?.Value.ToString()
                });
            }
        }

        return fields;
    }

    private List<Property> ExtractProperties(ClassDeclarationSyntax classDecl)
    {
        var properties = new List<Property>();
        var propertyDeclarations = classDecl.Members.OfType<PropertyDeclarationSyntax>();

        foreach(var propDecl in propertyDeclarations)
        {
            var visibility = GetVisibilitySymbol(propDecl.Modifiers);

            var accessors = propDecl.AccessorList?.Accessors.Select(accessor => new PropertyAccessor
                    {
                        Type = GetAccessorType(accessor.Keyword),
                        // accessor visibility defaults to property visibility if not explicitly specified
                        Visibility = GetVisibilitySymbol(accessor.Modifiers, visibility),
                    }).ToList();

            properties.Add(new Property
            {
                Name = propDecl.Identifier.Text,
                Type = propDecl.Type.ToString(),
                Visibility = visibility,
                Accessors = accessors,
                IsStatic = propDecl.Modifiers.Any(m => m.Text == "static"),
                DefaultValue = propDecl.Initializer?.Value.ToString()
            });
        }

        return properties;
    }

    private List<Method> ExtractMethods(ClassDeclarationSyntax classDecl)
    {
        var methods = new List<Method>();
        var methodDeclarations = classDecl.Members.OfType<MethodDeclarationSyntax>();

        foreach(var methodDecl in methodDeclarations)
        {
            methods.Add(new Method
            {
                Name = methodDecl.Identifier.Text,
                ReturnType = methodDecl.ReturnType.ToString(),
                Parameters = methodDecl.ParameterList.Parameters.Select(param => new Parameter
                {
                    Name = param.Identifier.Text,
                    Type = param.Type?.ToString(),
                    DefaultValue = param.Default?.Value.ToString()
                }).ToList(),
                Visibility = GetVisibilitySymbol(methodDecl.Modifiers),
                IsStatic = methodDecl.Modifiers.Any(m => m.Text == "static")
                
            });
        }

        return methods;
    }

    //private ClassDiagram GenerateClassDiagram(ClassDeclarationSyntax classDecl)
    //{
    //    var diagram = new StringBuilder();
    //    var className = classDecl.Identifier.Text;
        
    //    // Calculate box width based on content
    //    int maxWidth = className.Length + 4;
        
    //    // Get all members to calculate max width
    //    var fields = classDecl.Members.OfType<FieldDeclarationSyntax>().ToList();
    //    var properties = classDecl.Members.OfType<PropertyDeclarationSyntax>().ToList();
    //    var methods = classDecl.Members.OfType<MethodDeclarationSyntax>().ToList();
        
    //    // Calculate max width from all members
    //    foreach (var field in fields)
    //    {
    //        foreach (var variable in field.Declaration.Variables)
    //        {
    //            string fieldStr = $"{GetVisibilitySymbol(field.Modifiers)} {variable.Identifier.Text} : {field.Declaration.Type}";
    //            maxWidth = Math.Max(maxWidth, fieldStr.Length + 2);
    //        }
    //    }
        
    //    foreach (var prop in properties)
    //    {
    //        string propStr = $"{GetVisibilitySymbol(prop.Modifiers)} {prop.Identifier.Text} : {prop.Type}";
    //        maxWidth = Math.Max(maxWidth, propStr.Length + 2);
    //    }
        
    //    foreach (var method in methods)
    //    {
    //        string methodStr = FormatMethod(method);
    //        maxWidth = Math.Max(maxWidth, methodStr.Length + 2);
    //    }
        
    //    // Limit max width for readability
    //    maxWidth = Math.Min(maxWidth, 80);
        
    //    // Top border
    //    diagram.AppendLine("+" + new string('-', maxWidth) + "+");
        
    //    // Class name (centered)
    //    diagram.AppendLine("|" + CenterText(className, maxWidth) + "|");
        
    //    // Separator after class name
    //    diagram.AppendLine("+" + new string('-', maxWidth) + "+");
        
    //    // Fields section
    //    if (fields.Any())
    //    {
    //        foreach (var field in fields)
    //        {
    //            foreach (var variable in field.Declaration.Variables)
    //            {
    //                string fieldStr = $"{GetVisibilitySymbol(field.Modifiers)} {variable.Identifier.Text} : {field.Declaration.Type}";
    //                if (field.Modifiers.Any(m => m.Text == "static"))
    //                    fieldStr += " {static}";
    //                if (field.Modifiers.Any(m => m.Text == "const"))
    //                    fieldStr += " {const}";
    //                if (field.Modifiers.Any(m => m.Text == "readonly"))
    //                    fieldStr += " {readonly}";
                        
    //                diagram.AppendLine("| " + PadRight(fieldStr, maxWidth - 1) + "|");
    //            }
    //        }
    //    }
        
    //    // Properties section
    //    if (properties.Count != 0)
    //    {
    //        foreach (var prop in properties)
    //        {
    //            string propStr = $"{GetVisibilitySymbol(prop.Modifiers)} {prop.Identifier.Text} : {prop.Type}";
    //            if (prop.Modifiers.Any(m => m.Text == "static"))
    //                propStr += " {static}";
                    
    //            diagram.AppendLine("| " + PadRight(propStr, maxWidth - 1) + "|");
    //        }
    //    }
        
    //    // Separator before methods
    //    if (methods.Count != 0 && (fields.Count != 0|| properties.Count != 0))
    //    {
    //        diagram.AppendLine("+" + new string('-', maxWidth) + "+");
    //    }
        
    //    // Methods section
    //    if (methods.Count != 0)
    //    {
    //        foreach (var method in methods)
    //        {
    //            string methodStr = FormatMethod(method);
    //            diagram.AppendLine("| " + PadRight(methodStr, maxWidth - 1) + "|");
    //        }
    //    }
        
    //    // Bottom border
    //    diagram.AppendLine("+" + new string('-', maxWidth) + "+");
        
    //    return diagram.ToString();
    //}

    private Visibility GetVisibilitySymbol(SyntaxTokenList modifiers, Visibility defaultVis = Visibility.Private)
    {
        if (modifiers.Any(m => m.Text == "public"))
            return Visibility.Public;
        else if (modifiers.Any(m => m.Text == "private"))
            return Visibility.Private;
        else if (modifiers.Any(m => m.Text == "protected"))
            return Visibility.Protected;
        else if (modifiers.Any(m => m.Text == "internal"))
            return Visibility.Internal;

        return defaultVis;
    }

    private AccessorType GetAccessorType(SyntaxToken modifier)
    {
        if (modifier.Text == "get")
            return AccessorType.Get;
        else if (modifier.Text == "set")
            return AccessorType.Set;
        else if (modifier.Text == "init")
            return AccessorType.Init;

        return AccessorType.Get; // default to get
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