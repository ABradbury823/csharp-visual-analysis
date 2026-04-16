using System.Diagnostics.CodeAnalysis;

namespace Analyzer.Models;

/// <summary>
/// Represents metadata describing a type, including its name and namespace information.
/// </summary>
[ExcludeFromCodeCoverage]
public abstract record TypeData
{
    /// <summary>
    /// The kind of the type, such as class, struct, interface, or enum.
    /// </summary>
    public virtual string TypeKind => "UnknownType";
    /// <summary>
    /// The simple name of the type, without any namespace information.
    /// </summary>
    public string Name { get; set; } = null!;
    /// <summary>
    /// The namespace of the type. If the type is declared in the global namespace, this property is an empty string.
    /// </summary>
    public string Namespace { get; set; } = string.Empty;
    /// <summary>
    /// The fully qualified name of the type, including its namespace if present.
    /// If the namespace is empty (i.e., the type is in the global namespace), this is equivalent to the <see cref="Name"/> property.
    /// </summary>
    public string FullyQualifiedName => string.IsNullOrEmpty(Namespace) ? Name : $"{Namespace}.{Name}";
}

/// <summary>
/// Represents the data of a class defintion found in C# source code.
/// </summary>
[ExcludeFromCodeCoverage]
public record ClassData : TypeData
{
    public override string TypeKind => "Class";

    /// <summary>
    /// The list of base types (classes and interfaces) inherited or implemented by the class.
    /// The first element in the list is the base class (if any), and the subsequent elements are implemented interfaces (if any).
    /// </summary>
    public List<string> BaseTypes { get; set; } = [];

    /// <summary>
    /// The list of fields defined in the class. Each <see cref="FieldData"/> object represents a field definition found in the class.
    /// </summary>
    public List<FieldData> Fields { get; set; } = [];

    /// <summary>
    /// The list of properties defined in the class. Each <see cref="PropertyData"/> object represents a property definition found in the class.
    /// </summary>
    public List<PropertyData> Properties { get; set; } = [];

    /// <summary>
    /// The list of methods defined in the class. Each <see cref="MethodData"/> object represents a method definition found in the class.
    /// </summary>
    public List<MethodData> Methods { get; set; } = [];
}

/// <summary>
/// Represents the data of a struct definition found in C# source code.
/// </summary>
[ExcludeFromCodeCoverage]
public record StructData : TypeData
{
    public override string TypeKind => "Struct";

    /// <summary>
    /// The list of base types implemented by the struct.
    /// Structs cannot inherit from other structs or classes, but they can implement interfaces.
    /// </summary>
    public List<string> BaseTypes { get; set; } = [];

    /// <summary>
    /// The list of fields defined in the class. Each <see cref="FieldData"/> object represents a field definition found in the class.
    /// </summary>
    public List<FieldData> Fields { get; set; } = [];

    /// <summary>
    /// The list of properties defined in the class. Each <see cref="PropertyData"/> object represents a property definition found in the class.
    /// </summary>
    public List<PropertyData> Properties { get; set; } = [];

    /// <summary>
    /// The list of methods defined in the class. Each <see cref="MethodData"/> object represents a method definition found in the class.
    /// </summary>
    public List<MethodData> Methods { get; set; } = [];
}

/// <summary>
/// Represents the data of an interface definition found in C# source code.
/// </summary>
[ExcludeFromCodeCoverage]
public record InterfaceData : TypeData
{
    public override string TypeKind => "Interface";

    /// <summary>
    /// The list of base types (interfaces) inherited by the interface.
    /// Interfaces can inherit from multiple other interfaces, but they cannot inherit from classes or structs.
    /// </summary>
    public List<string> BaseTypes { get; set; } = [];

    /// <summary>
    /// The list of properties defined in the class. Each <see cref="PropertyData"/> object represents a property definition found in the class.
    /// </summary>
    public List<PropertyData> Properties { get; set; } = [];

    /// <summary>
    /// The list of methods defined in the class. Each <see cref="MethodData"/> object represents a method definition found in the class.
    /// </summary>
    public List<MethodData> Methods { get; set; } = [];
}

/// <summary>
/// Represents the data of an enum definition found in C# source code.
/// </summary>
[ExcludeFromCodeCoverage]
public record EnumData : TypeData
{
    public override string TypeKind => "Enum";

    /// <summary>
    /// The list of members defined in the enum. Each <see cref="EnumMemberData"/> object represents a member definition found in the enum.
    /// </summary>
    public List<EnumMemberData> Members { get; set; } = [];
}