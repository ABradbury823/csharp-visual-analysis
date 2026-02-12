using System.Diagnostics.CodeAnalysis;

namespace Analyzer.Models;

[ExcludeFromCodeCoverage]
public record ClassData
{
    public required string Name { get; init; }
    public required List<FieldData> Fields { get; init; }
    public required List<PropertyData> Properties { get; init; }
    public required List<MethodData> Methods { get; init; }
}

[ExcludeFromCodeCoverage]
public record FieldData
{
    public required string Name { get; init; }
    public required string Type { get; init; }
    public required Visibility Visibility { get; init; }
    public bool IsStatic { get; init; } = false;
    public bool IsConstant { get; init; } = false;
    public bool IsReadOnly { get; init; } = false;
    public string? DefaultValue { get; init; }
}

[ExcludeFromCodeCoverage]
public record PropertyData
{
    public required string Name { get; init; }
    public required string Type { get; init; }
    public required Visibility Visibility { get; init; }
    public List<AccessorData>? Accessors { get; init; }
    public bool IsStatic { get; init; } = false;
    public string? DefaultValue { get; init; }
}

[ExcludeFromCodeCoverage]
public record AccessorData
{
    public required AccessorType Type { get; init; }
    public required Visibility Visibility { get; init; }
}

[ExcludeFromCodeCoverage]
public record MethodData
{
    public required string Name { get; init; }
    public required string ReturnType { get; init; }
    public required List<ParameterData> Parameters { get; init; }
    public required Visibility Visibility { get; init; }
    public bool IsStatic { get; init; } = false;
    public bool IsAbstract { get; init; } = false;
    public bool IsVirtual { get; init; } = false;
    public bool IsOverride { get; init; } = false;
}

[ExcludeFromCodeCoverage]
public record ParameterData
{
    public required string Name { get; init; }
    public string? Type { get; init; }
    public string? DefaultValue { get; init; }
    public bool IsOptional { get; init; } = false;
    public bool IsRef { get; init; } = false;
    public bool IsOut { get; init; } = false;
}

public enum AccessorType
{
    Get,
    Set,
    Init
}

public enum Visibility
{
    Public,
    Private,
    Protected,
    Internal
}
