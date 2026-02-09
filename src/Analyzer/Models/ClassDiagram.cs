using System;
using System.Collections.Generic;
using System.Text;

namespace Analyzer.Models;

public record ClassDiagram
{
    public required string Name { get; init; }
    public required List<Field> Fields { get; init; }
    public required List<Property> Properties { get; init; }
    public required List<Method> Methods { get; init; }
}

public record Field
{
    public required string Name { get; init; }
    public required string Type { get; init; }
    public required Visibility Visibility { get; init; }
    public bool IsStatic { get; init; }
    public bool IsConstant { get; init; }
    public bool IsReadOnly { get; init; }
    public string? DefaultValue { get; init; }
}

public record Property
{
    public required string Name { get; init; }
    public required string Type { get; init; }
    public required Visibility Visibility { get; init; }
    public required List<PropertyAccessor> Accessors { get; init; }
    public bool IsStatic { get; init; }
    public string? DefaultValue { get; init; }
}

public record PropertyAccessor
{
    public required AccessorType Type { get; init; }
    public required Visibility Visibility { get; init; }
}

public record Method
{
    public required string Name { get; init; }
    public required string ReturnType { get; init; }
    public required List<Parameter> Parameters { get; init; }
}

public record Parameter
{
    public required string Name { get; init; }
    public required string Type { get; init; }
    public string? DefaultValue { get; init; }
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
