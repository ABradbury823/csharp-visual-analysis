using System.Diagnostics.CodeAnalysis;

namespace Analyzer.Models;

[ExcludeFromCodeCoverage]
public record AnalysisResult
{
    public List<ClassData> Classes { get; set; } = [];
    public List<StructData> Structs { get; set; } = [];
    public List<InterfaceData> Interfaces { get; set; } = [];
    public List<EnumData> Enums { get; set; } = [];
}
