using System.Diagnostics.CodeAnalysis;

namespace Analyzer.Models;

/// <summary>
/// The result of analyzing C# source code, containing lists of classes, structs, interfaces, enums, and relationships found in the code.
/// </summary>
[ExcludeFromCodeCoverage]
public record AnalysisResult
{
    /// <summary>
    /// The list of classes found in the analyzed C# source code. Each <see cref="ClassData"/> object represents a class definition.
    /// </summary>
    public List<ClassData> Classes { get; set; } = [];

    /// <summary>
    /// The list of structs found in the analyzed C# source code. Each <see cref="StructData"/> object represents a struct definition.
    /// </summary>
    public List<StructData> Structs { get; set; } = [];

    /// <summary>
    /// The list of interfaces found in the analyzed C# source code. Each <see cref="InterfaceData"/> object represents an interface definition.
    /// </summary>
    public List<InterfaceData> Interfaces { get; set; } = [];

    /// <summary>
    /// The list of enums found in the analyzed C# source code. Each <see cref="EnumData"/> object represents an enum definition.
    /// </summary>
    public List<EnumData> Enums { get; set; } = [];

    /// <summary>
    /// The list of relationships found in the analyzed C# source code. Each <see cref="RelationshipData"/> object represents a relationship between two elements.
    /// </summary>
    public List<RelationshipData> Relationships { get; set; } = [];
}