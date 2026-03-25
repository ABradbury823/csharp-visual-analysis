using Analyzer.Extractors.Common;
using Analyzer.Models;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Analyzer.Extractors;

public class PropertyExtractor() : IPropertyExtractor
{
    /// <summary>
    /// Extracts the properties defined in the specified type declaration.
    /// </summary>
    /// <param name="typeDecl">The type declaration syntax node from which to extract property information.</param>
    /// <param name="defaultVisibility">The default visibility to use for properties that do not explicitly specify one.</param>
    /// <returns>A list of Property objects representing the properties declared in the type. The list is empty if the type
    /// contains no properties.</returns>
    public List<PropertyData> ExtractProperties(TypeDeclarationSyntax typeDecl, Visibility defaultVisibility)
    {
        var properties = new List<PropertyData>();
        var propertyDeclarations = typeDecl.Members.OfType<PropertyDeclarationSyntax>();

        foreach (var propDecl in propertyDeclarations)
        {
            var visibility = VisibilityExtractor.GetVisibilitySymbol(propDecl.Modifiers, defaultVisibility);

            // if accessors are missing, this means an expression-bodied property, which has an implicit getter with the same visibility as the property itself

            var accessors = propDecl.AccessorList != null ?
                propDecl.AccessorList.Accessors.Select(accessor => new AccessorData
                {
                    Type = VisibilityExtractor.GetAccessorType(accessor.Keyword),
                    // accessor visibility defaults to property visibility if not explicitly specified
                    Visibility = VisibilityExtractor.GetVisibilitySymbol(accessor.Modifiers, visibility),
                }).ToList() :
                [new AccessorData { Type = AccessorType.Get, Visibility = visibility }];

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
}