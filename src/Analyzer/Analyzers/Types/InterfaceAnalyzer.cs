using Analyzer.Extractors;
using Analyzer.Extractors.Common;
using Analyzer.Models;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Analyzer.Analyzers.Types;

public class InterfaceAnalyzer(
    IPropertyExtractor propertyExtractor,
    IMethodExtractor methodExtractor) : ITypeAnalyzer<InterfaceData>
{
    private readonly IPropertyExtractor _propertyExtractor = propertyExtractor;
    private readonly IMethodExtractor _methodExtractor = methodExtractor;

    /// <summary>
    /// Initializes a new instance of the InterfaceAnalyzer class using default property and method extractors.
    /// </summary>
    /// <remarks>This constructor provides a convenient way to create an InterfaceAnalyzer with standard
    /// extractors. Use this overload when custom extractors are not required.</remarks>
    public InterfaceAnalyzer() : this(
        new PropertyExtractor(), 
        new MethodExtractor())
    {

    }

    private const Visibility DefaultMemberVisibility = Visibility.Public;

    /// <summary>
    /// Determines whether this analyzer can handle the given member declaration. 
    /// This analyzer can handle member declarations that are interface declarations (i.e., instances of <see cref="InterfaceDeclarationSyntax"/>).
    /// </summary>
    /// <param name="member">The member to validate</param>
    /// <returns>True if the member is an interface declaration; otherwise, false.</returns>
    public bool CanHandle(MemberDeclarationSyntax member) => member is InterfaceDeclarationSyntax;

    /// <summary>
    /// Analyzes an interface member and extracts its data.
    /// </summary>
    /// <param name="member">The member to analyze.</param>
    /// <returns>A <see cref="InterfaceData"/> object representing the analyzed interface.</returns>
    /// <exception cref="ArgumentException">Thrown when the member is not an InterfaceDeclarationSyntax.</exception>
    public InterfaceData Analyze(MemberDeclarationSyntax member)
    {
        var interfaceDecl = member as InterfaceDeclarationSyntax ??
            throw new ArgumentException("Member must be an InterfaceDeclarationSyntax", nameof(member));

        return new InterfaceData
        {
            Name = interfaceDecl.Identifier.Text,
            Namespace = NamespaceExtractor.ExtractNamespace(interfaceDecl),
            BaseTypes = DependencyExtractor.ExtractBaseTypes(interfaceDecl),
            Properties = _propertyExtractor.ExtractProperties(interfaceDecl, DefaultMemberVisibility),
            Methods = _methodExtractor.ExtractMethods(interfaceDecl, DefaultMemberVisibility)
        };
    }
}