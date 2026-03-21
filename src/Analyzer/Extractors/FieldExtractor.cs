using Analyzer.Extractors.Common;
using Analyzer.Models;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Analyzer.Extractors;

public class FieldExtractor() : IFieldExtractor
{
    /// <summary>
    /// Extracts information about all fields declared in the specified type declaration.
    /// </summary>
    /// <param name="typeDecl">The type declaration syntax node from which to extract field information. Cannot be null.</param>
    /// <param name="defaultVisibility">The default visibility to use for fields that do not explicitly specify one. Cannot be null.</param>
    /// <returns>A list of <see cref="FieldData"/> objects representing each field declared in the type. The list is empty if the
    /// type contains no fields.</returns>
    public List<FieldData> ExtractFields(TypeDeclarationSyntax typeDecl, Visibility defaultVisibility)
    {
        var fields = new List<FieldData>();
        var fieldDeclarations = typeDecl.Members.OfType<FieldDeclarationSyntax>();

        foreach (var fieldDecl in fieldDeclarations)
        {
            foreach (var variable in fieldDecl.Declaration.Variables)
            {
                fields.Add(new FieldData
                {
                    Name = variable.Identifier.Text,
                    Type = fieldDecl.Declaration.Type.ToString(),
                    Visibility = VisibilityExtractor.GetVisibilitySymbol(fieldDecl.Modifiers, defaultVisibility),
                    IsStatic = fieldDecl.Modifiers.Any(m => m.Text == "static"),
                    IsConstant = fieldDecl.Modifiers.Any(m => m.Text == "const"),
                    IsReadOnly = fieldDecl.Modifiers.Any(m => m.Text == "readonly"),
                    DefaultValue = variable.Initializer?.Value.ToString()
                });
            }
        }

        return fields;
    }
}