using Analyzer.Extractors;
using Analyzer.Extractors.Common;
using Analyzer.Models;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Analyzer.Analyzers.Types;

public class StructAnalyzer(
    IFieldExtractor fieldExtractor,
    IPropertyExtractor propertyExtractor,
    IMethodExtractor methodExtractor) : ITypeAnalyzer<StructData>
{
    private readonly IFieldExtractor _fieldExtractor = fieldExtractor;
    private readonly IPropertyExtractor _propertyExtractor = propertyExtractor;
    private readonly IMethodExtractor _methodExtractor = methodExtractor;

    private const Visibility DefaultMemberVisibility = Visibility.Public;

    /// <summary>
    /// Initializes a new instance of the StructAnalyzer class using default field, property, and method extractors.
    /// </summary>
    /// <remarks>This constructor provides a convenient way to create a StructAnalyzer with standard
    /// extractors. Use this overload when custom extractors are not required.</remarks>
    public StructAnalyzer() : this(
        new FieldExtractor(), 
        new PropertyExtractor(), 
        new MethodExtractor())
    {

    }

    /// <summary>
    /// Determines whether this analyzer can handle the given member declaration. 
    /// This analyzer can handle member declarations that are struct declarations (i.e., instances of <see cref="StructDeclarationSyntax"/>).
    /// </summary>
    /// <param name="member">The member to validate</param>
    /// <returns>True if the member is a struct declaration; otherwise, false.</returns>
    public bool CanHandle(MemberDeclarationSyntax member) => member is StructDeclarationSyntax;

    /// <summary>
    /// Analyzes a struct member and extracts its data.
    /// </summary>
    /// <param name="member">The member to analyze.</param>
    /// <returns>A <see cref="StructData"/> object representing the analyzed struct.</returns>
    /// <exception cref="ArgumentException">Thrown when the member is not a StructDeclarationSyntax.</exception>
    public StructData Analyze(MemberDeclarationSyntax member)
    {
        var structDecl = member as StructDeclarationSyntax ??
            throw new ArgumentException("Member must be a StructDeclarationSyntax", nameof(member));

        return new StructData
        {
            Name = structDecl.Identifier.Text,
            Namespace = NamespaceExtractor.ExtractNamespace(structDecl),
            BaseTypes = DependencyExtractor.ExtractBaseTypes(structDecl),
            Fields = _fieldExtractor.ExtractFields(structDecl, DefaultMemberVisibility),
            Properties = _propertyExtractor.ExtractProperties(structDecl, DefaultMemberVisibility),
            Methods = _methodExtractor.ExtractMethods(structDecl, DefaultMemberVisibility)
        };
    }
}