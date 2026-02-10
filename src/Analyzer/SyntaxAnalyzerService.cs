using Analyzer.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Text;
using System.Linq;

namespace Analyzer;

public class SyntaxAnalyzerService
{
    /// <summary>
    /// Analyzes the specified C# source code and extracts class diagrams representing each class definition found.
    /// </summary>
    /// <param name="sourceCode">The C# source code to analyze. Cannot be null or empty.</param>
    /// <returns>A list of <see cref="ClassDiagram"/> objects, each representing a class found in the source code. The list is
    /// empty if no classes are present.</returns>
    public static List<ClassDiagram> AnalyzeCode(string sourceCode)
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

    /// <summary>
    /// Extracts class information from the specified class declaration syntax node and creates a corresponding class
    /// diagram representation.
    /// </summary>
    /// <param name="classDecl">The syntax node representing the class declaration to extract information from. Cannot be null.</param>
    /// <returns>A ClassDiagram object containing the name, fields, properties, and methods extracted from the specified class
    /// declaration.</returns>
    private static ClassDiagram ExtractClassInfo(ClassDeclarationSyntax classDecl)
    {
        return new ClassDiagram
        {
            Name = classDecl.Identifier.Text,
            Fields = ExtractFields(classDecl),
            Properties = ExtractProperties(classDecl),
            Methods = ExtractMethods(classDecl)
        };
    }

    /// <summary>
    /// Extracts information about all fields declared in the specified class declaration.
    /// </summary>
    /// <param name="classDecl">The class declaration syntax node from which to extract field information. Cannot be null.</param>
    /// <returns>A list of <see cref="Field"/> objects representing each field declared in the class. The list is empty if the
    /// class contains no fields.</returns>
    private static List<Field> ExtractFields(ClassDeclarationSyntax classDecl)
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

    /// <summary>
    /// Extracts the properties defined in the specified class declaration.
    /// </summary>
    /// <param name="classDecl">The class declaration syntax node from which to extract property information.</param>
    /// <returns>A list of Property objects representing the properties declared in the class. The list is empty if the class
    /// contains no properties.</returns>
    private static List<Property> ExtractProperties(ClassDeclarationSyntax classDecl)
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

    /// <summary>
    /// Extracts all method declarations from the specified class declaration syntax node.
    /// </summary>
    /// <param name="classDecl">The class declaration syntax node from which to extract method information. Cannot be null.</param>
    /// <returns>A list of Method objects representing each method declared in the specified class. The list will be empty if the
    /// class contains no methods.</returns>
    private static List<Method> ExtractMethods(ClassDeclarationSyntax classDecl)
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

    /// <summary>
    /// Determines the visibility level based on the specified list of syntax modifiers.
    /// </summary>
    /// <param name="modifiers">A list of syntax tokens representing access modifiers to evaluate. Typically contains tokens such as "public",
    /// "private", "protected", or "internal".</param>
    /// <param name="defaultVis">The default visibility to return if no recognized access modifier is present in the list. Defaults to <see
    /// cref="Visibility.Private"/>.</param>
    /// <returns>A <see cref="Visibility"/> value corresponding to the first recognized access modifier in the list, or the
    /// specified default visibility if none are found.</returns>
    private static Visibility GetVisibilitySymbol(SyntaxTokenList modifiers, Visibility defaultVis = Visibility.Private)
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

    /// <summary>
    /// Determines the accessor type represented by the specified syntax token.
    /// </summary>
    /// <param name="modifier">The syntax token to evaluate. The token's text should be "get", "set", or "init" to correspond to a property
    /// accessor.</param>
    /// <returns>An AccessorType value that corresponds to the specified modifier. Returns AccessorType.Get if the modifier does
    /// not match a known accessor.</returns>
    private static AccessorType GetAccessorType(SyntaxToken modifier)
    {
        if (modifier.Text == "get")
            return AccessorType.Get;
        else if (modifier.Text == "set")
            return AccessorType.Set;
        else if (modifier.Text == "init")
            return AccessorType.Init;

        return AccessorType.Get; // default to get
    }
}