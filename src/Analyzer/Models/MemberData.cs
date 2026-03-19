using System.Diagnostics.CodeAnalysis;

namespace Analyzer.Models;

#region Fields

/// <summary>
/// Represents a field definition found in C# source code.
/// </summary>
[ExcludeFromCodeCoverage]
public record FieldData
{
    /// <summary>
    /// The name of the field.
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// The type of the field.
    /// </summary>
    public string Type { get; set; } = null!;

    /// <summary>
    /// The <see cref="Visibility"/> of the field (public, private, protected, or internal).
    /// </summary>
    public Visibility Visibility { get; set; }

    /// <summary>
    /// Is the field <c>static</c>?
    /// </summary>
    public bool IsStatic { get; set; } = false;

    /// <summary>
    /// Is the field <c>const</c>?
    /// </summary>
    public bool IsConstant { get; set; } = false;

    /// <summary>
    /// Is the field <c>readonly</c>?
    /// </summary>
    public bool IsReadOnly { get; set; } = false;

    /// <summary>
    /// The default value of the field.
    /// </summary>
    public string? DefaultValue { get; set; }
}

#endregion

#region Properties

/// <summary>
/// Represents a property definition found in C# source code.
/// </summary>
[ExcludeFromCodeCoverage]
public record PropertyData
{
    /// <summary>
    /// The name of the property.
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// The type of the property.
    /// Return type for the getter and parameter type for the setter/initter.
    /// </summary>
    public string Type { get; set; } = null!;

    /// <summary>
    /// The <see cref="Visibility"/> of the property (public, private, protected, or internal).
    /// </summary>
    public Visibility Visibility { get; set; }

    /// <summary>
    /// The list of accessors (get, set, or init) defined for the property. Each <see cref="AccessorData"/> object represents an accessor definition found in the property.
    /// </summary>
    public List<AccessorData> Accessors { get; set; } = [];

    /// <summary>
    /// Is the property <c>static</c>?
    /// </summary>
    public bool IsStatic { get; set; } = false;

    /// <summary>
    /// The default value of the property.
    /// </summary>
    public string? DefaultValue { get; set; }
}

/// <summary>
/// Represents an accessor (get, set, or init) of a property definition found in C# source code.
/// </summary>
[ExcludeFromCodeCoverage]
public record AccessorData
{
    /// <summary>
    /// The accessor's type (get, set, or init), represented by the <see cref="AccessorType"/> enum.
    /// </summary>
    public AccessorType Type { get; set; }

    /// <summary>
    /// The <see cref="Visibility"/> of the accessor (public, private, protected, or internal).
    /// </summary>
    public Visibility Visibility { get; set; }
}

/// <summary>
/// Denotes the type of an accessor of a property definition found in C# source code.
/// </summary>
public enum AccessorType
{
    Get,
    Set,
    Init
}

#endregion

#region Methods

/// <summary>
/// Represents a method definition found in C# source code.
/// </summary>
[ExcludeFromCodeCoverage]
public record MethodData
{
    /// <summary>
    /// The name of the method.
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// The return type of the method.
    /// </summary>
    public string ReturnType { get; set; } = null!;

    /// <summary>
    /// The <see cref="Visibility"/> of the method (public, private, protected, or internal).
    /// </summary>
    public Visibility Visibility { get; set; }

    /// <summary>
    /// The list of parameters for the method. Each <see cref="ParameterData"/> object represents a parameter definition found in the method.
    /// </summary>
    public List<ParameterData> Parameters { get; set; } = [];

    /// <summary>
    /// Is the method <c>static</c>?
    /// </summary>
    public bool IsStatic { get; set; } = false;

    /// <summary>
    /// Is the method <c>abstract</c>?
    /// </summary>
    public bool IsAbstract { get; set; } = false;

    /// <summary>
    /// Is the method <c>virtual</c>?
    /// </summary>
    public bool IsVirtual { get; set; } = false;

    /// <summary>
    /// Is the method an <c>override</c>?
    /// </summary>
    public bool IsOverride { get; set; } = false;
}

/// <summary>
/// Represents a method parameter definition found in C# source code.
/// </summary>
[ExcludeFromCodeCoverage]
public record ParameterData
{
    /// <summary>
    /// The name of the parameter.
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// The type of the parameter.
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// The default value of the parameter.
    /// </summary>
    public string? DefaultValue { get; set; }

    /// <summary>
    /// Is the parameter optional?
    /// A parameter is optional if it has a default value assigned in the method signature.
    /// </summary>
    public bool IsOptional => DefaultValue != null;

    /// <summary>
    /// Is the parameter a <c>ref</c>?
    /// </summary>
    public bool IsRef { get; set; } = false;

    /// <summary>
    /// Is the parameter an <c>out</c>?
    /// </summary>
    public bool IsOut { get; set; } = false;
}

#endregion

#region Enums

/// <summary>
/// Represents a single member of an enum definition found in C# source code.
/// </summary>
[ExcludeFromCodeCoverage]
public record EnumMemberData
{
    /// <summary>
    /// The name of the enum member.
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// The value assigned to the enum member.
    /// </summary>
    public string? Value { get; set; }
}

#endregion

/// <summary>
/// Denotes the access modifier of an element definition found in C# source code.
/// </summary>
public enum Visibility
{
    Public,
    Private,
    Protected,
    Internal
}