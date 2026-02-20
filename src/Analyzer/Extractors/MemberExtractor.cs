using Analyzer.Models;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Analyzer.Extractors
{
    public static class MemberExtractor
    {
        /// <summary>
        /// Extracts information about all fields declared in the specified class declaration.
        /// </summary>
        /// <param name="classDecl">The class declaration syntax node from which to extract field information. Cannot be null.</param>
        /// <returns>A list of <see cref="FieldData"/> objects representing each field declared in the class. The list is empty if the
        /// class contains no fields.</returns>
        public static List<FieldData> ExtractFields(ClassDeclarationSyntax classDecl)
        {
            var fields = new List<FieldData>();
            var fieldDeclarations = classDecl.Members.OfType<FieldDeclarationSyntax>();

            foreach (var fieldDecl in fieldDeclarations)
            {
                foreach (var variable in fieldDecl.Declaration.Variables)
                {
                    fields.Add(new FieldData
                    {
                        Name = variable.Identifier.Text,
                        Type = fieldDecl.Declaration.Type.ToString(),
                        Visibility = VisibilityExtractor.GetVisibilitySymbol(fieldDecl.Modifiers),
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
        public static List<PropertyData> ExtractProperties(ClassDeclarationSyntax classDecl)
        {
            var properties = new List<PropertyData>();
            var propertyDeclarations = classDecl.Members.OfType<PropertyDeclarationSyntax>();

            foreach (var propDecl in propertyDeclarations)
            {
                var visibility = VisibilityExtractor.GetVisibilitySymbol(propDecl.Modifiers);

                // if accessors are missing, this means an expression-bodied property, which has an implicit getter with the same visibility as the property itself
                
                var accessors = propDecl.AccessorList != null ? 
                    propDecl.AccessorList.Accessors.Select(accessor => new AccessorData
                {
                    Type = VisibilityExtractor.GetAccessorType(accessor.Keyword),
                    // accessor visibility defaults to property visibility if not explicitly specified
                    Visibility = VisibilityExtractor.GetVisibilitySymbol(accessor.Modifiers, visibility),
                }).ToList() : [new AccessorData { Type = AccessorType.Get, Visibility = visibility }];

                properties.Add(new PropertyData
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
        public static List<MethodData> ExtractMethods(ClassDeclarationSyntax classDecl)
        {
            var methods = new List<MethodData>();
            var methodDeclarations = classDecl.Members.OfType<MethodDeclarationSyntax>();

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
                    Visibility = VisibilityExtractor.GetVisibilitySymbol(methodDecl.Modifiers),
                    IsStatic = methodDecl.Modifiers.Any(m => m.Text == "static"),
                    IsAbstract = methodDecl.Modifiers.Any(m => m.Text == "abstract"),
                    IsVirtual = methodDecl.Modifiers.Any(m => m.Text == "virtual"),
                    IsOverride = methodDecl.Modifiers.Any(m => m.Text == "override")
                });
            }

            return methods;
        }
    }
}
