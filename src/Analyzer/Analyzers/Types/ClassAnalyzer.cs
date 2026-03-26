using Analyzer.Extractors;
using Analyzer.Extractors.Common;
using Analyzer.Models;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Analyzer.Analyzers.Types;

public class ClassAnalyzer(
    IFieldExtractor fieldExtractor,
    IPropertyExtractor propertyExtractor,
    IMethodExtractor methodExtractor) : ITypeAnalyzer<ClassData>
{
    private readonly IFieldExtractor _fieldExtractor = fieldExtractor;
    private readonly IPropertyExtractor _propertyExtractor = propertyExtractor;
    private readonly IMethodExtractor _methodExtractor = methodExtractor;

    private const Visibility DefaultMemberVisibility = Visibility.Private;

    /// <summary>
    /// Initializes a new instance of the ClassAnalyzer class using default field, property, and method extractors.
    /// </summary>
    /// <remarks>This constructor provides a convenient way to create a ClassAnalyzer with standard
    /// extractors. Use this overload when custom extractors are not required.</remarks>
    public ClassAnalyzer() : this(
        new FieldExtractor(), 
        new PropertyExtractor(), 
        new MethodExtractor())
    {

    }

    /// <summary>
    /// Determines whether this analyzer can handle the given member declaration. 
    /// This analyzer can handle member declarations that are class declarations (i.e., instances of <see cref="ClassDeclarationSyntax"/>).
    /// </summary>
    /// <param name="member">The member to validate</param>
    /// <returns>True if the member is a class declaration; otherwise, false.</returns>
    public bool CanHandle(MemberDeclarationSyntax member) => member is ClassDeclarationSyntax;

    /// <summary>
    /// Analyzes a class member and extracts its data.
    /// </summary>
    /// <param name="member">The member to analyze.</param>
    /// <returns>A <see cref="ClassData"/> object representing the analyzed class.</returns>
    /// <exception cref="ArgumentException">Thrown when the member is not a ClassDeclarationSyntax.</exception>
    public ClassData Analyze(MemberDeclarationSyntax member)
    {
        var classDecl = member as ClassDeclarationSyntax ??
            throw new ArgumentException("Member must be a ClassDeclarationSyntax", nameof(member));

        return new ClassData
        {
            Name = classDecl.Identifier.Text,
            Namespace = NamespaceExtractor.ExtractNamespace(classDecl),
            BaseTypes = DependencyExtractor.ExtractBaseTypes(classDecl),
            Fields = _fieldExtractor.ExtractFields(classDecl, DefaultMemberVisibility),
            Properties = _propertyExtractor.ExtractProperties(classDecl, DefaultMemberVisibility),
            Methods = _methodExtractor.ExtractMethods(classDecl, DefaultMemberVisibility)
        };
    }
}