using Analyzer.Models;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Analyzer.Extractors;

public class EnumMemberExtractor : IEnumMemberExtractor
{
    /// <summary>
    /// Extracts the members of an enum declaration and returns a list of EnumMemberData objects containing the name and value of each member.
    /// </summary>
    /// <param name="enumDecl">The enum declaration syntax node to extract members from.</param>
    /// <returns>A list of EnumMemberData objects representing the members of the enum.</returns>
    public List<EnumMemberData> ExtractEnumMembers(EnumDeclarationSyntax enumDecl)
    {
        var members = new List<EnumMemberData>();
        var memberDeclarations = enumDecl.Members;
        foreach (var memberDecl in memberDeclarations)
        {
            members.Add(new EnumMemberData
            {
                Name = memberDecl.Identifier.Text,
                Value = memberDecl.EqualsValue?.Value.ToString()
            });
        }
        return members;
    }
}
