using System.Diagnostics.CodeAnalysis;

namespace Analyzer.Models;

[ExcludeFromCodeCoverage]
public record ClassData
{
    public string Name { get; set; } = null!;
    public List<FieldData> Fields { get; set; } = null!;
    public List<PropertyData> Properties { get; set; } = null!;
    public List<MethodData> Methods { get; set; } = null!;
}

[ExcludeFromCodeCoverage]
public record StructData
{
    public string Name { get; set; } = null!;
    public List<FieldData> Fields { get; set; } = null!;
    public List<PropertyData> Properties { get; set; } = null!;
    public List<MethodData> Methods { get; set; } = null!;
}

[ExcludeFromCodeCoverage]
public record InterfaceData
{
    public string Name { get; set; } = null!;
    public List<PropertyData> Properties { get; set; } = null!;
    public List<MethodData> Methods { get; set; } = null!;
}

[ExcludeFromCodeCoverage]
public record EnumData
{
    public string Name { get; set; } = null!;
    public List<EnumMemberData> Members { get; set; } = null!;
}

[ExcludeFromCodeCoverage]
public record EnumMemberData
{
    public string Name { get; set; } = null!;
    public string? Value { get; set; }
}

[ExcludeFromCodeCoverage]
public record FieldData
{
    public string Name { get; set; } = null!;
    public string Type { get; set; } = null!;
    public Visibility Visibility { get; set; }
    public bool IsStatic { get; set; } = false;
    public bool IsConstant { get; set; } = false;
    public bool IsReadOnly { get; set; } = false;
    public string? DefaultValue { get; set; }
}

[ExcludeFromCodeCoverage]
public record PropertyData
{
    public string Name { get; set; } = null!;
    public string Type { get; set; } = null!;
    public Visibility Visibility { get; set; }
    public List<AccessorData> Accessors { get; set; } = null!;
    public bool IsStatic { get; set; } = false;
    public string? DefaultValue { get; set; }
}

[ExcludeFromCodeCoverage]
public record AccessorData
{
    public AccessorType Type { get; set; }
    public Visibility Visibility { get; set; }
}

[ExcludeFromCodeCoverage]
public record MethodData
{
    public string Name { get; set; } = null!;
    public string ReturnType { get; set; } = null!;
    public List<ParameterData> Parameters { get; set; } = null!;
    public Visibility Visibility { get; set; }
    public bool IsStatic { get; set; } = false;
    public bool IsAbstract { get; set; } = false;
    public bool IsVirtual { get; set; } = false;
    public bool IsOverride { get; set; } = false;
}

[ExcludeFromCodeCoverage]
public record ParameterData
{
    public string Name { get; set; } = null!;
    public string? Type { get; set; }
    public string? DefaultValue { get; set; }
    public bool IsOptional { get; set; } = false;
    public bool IsRef { get; set; } = false;
    public bool IsOut { get; set; } = false;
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
