using Analyzer.Extractors;
using Analyzer.Extractors.Common;
using Analyzer.Models;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Analyzer.Analyzers.Types;

public class EnumAnalyzer(
    IEnumMemberExtractor enumMemberExtractor) : ITypeAnalyzer<EnumData>
{
    private readonly IEnumMemberExtractor _enumMemberExtractor = enumMemberExtractor;
    
    /// <summary>
    /// Initializes a new instance of the EnumAnalzer class using a default enum member extractor.
    /// </summary>
    /// <remarks>This constructor provides a convenient way to create an EnumAnalyzer with standard
    /// extractors. Use this overload when custom extractors are not required.</remarks>
    public EnumAnalyzer() : this(new EnumMemberExtractor())
    {

    }

    /// <summary>
    /// Determines whether this analyzer can handle the given member declaration. 
    /// This analyzer can handle member declarations that are enum declarations (i.e., instances of <see cref="EnumDeclarationSyntax"/>).
    /// </summary>
    /// <param name="member">The member to validate</param>
    /// <returns>True if the member is an enum declaration; otherwise, false.</returns>
    public bool CanHandle(MemberDeclarationSyntax member) => member is EnumDeclarationSyntax;

    /// <summary>
    /// Analyzes an enum and extracts its data.
    /// </summary>
    /// <param name="member">The member to analyze.</param>
    /// <returns>A <see cref="EnumData"/> object representing the analyzed enum.</returns>
    /// <exception cref="ArgumentException">Thrown when the member is not an EnumDeclarationSyntax.</exception>
    public EnumData Analyze(MemberDeclarationSyntax member)
    {
        var enumDecl = member as EnumDeclarationSyntax ??
            throw new ArgumentException("Member must be an EnumDeclarationSyntax", nameof(member));

        return new EnumData
        {
            Name = enumDecl.Identifier.Text,
            Namespace = NamespaceExtractor.ExtractNamespace(enumDecl),
            Members = _enumMemberExtractor.ExtractEnumMembers(enumDecl)
        };
    }
}