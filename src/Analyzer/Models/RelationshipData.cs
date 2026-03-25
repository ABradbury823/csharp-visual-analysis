using System.Diagnostics.CodeAnalysis;

namespace Analyzer.Models;

/// <summary>
/// Describes the type of relationship between two classes in a class diagram.
/// </summary>
public enum RelationshipType
{
    /// <summary>
    /// Denotes a generalization/specialization relationship between two elements.
    /// <br />
    /// 
    /// Example:
    /// <code>
    /// class BaseClass {}
    /// class DerivedClass : BaseClass {}
    /// </code>
    /// </summary>
    Inheritance,

    /// <summary>
    /// Denotes a realization relationship between two elements.
    /// <br />
    /// Example:
    /// <code>
    /// interface IInterface
    /// {
    ///     void DoSomething();
    /// }
    /// class ImplementingClass : IInterface
    /// {
    ///     public void DoSomething() {}
    /// }
    /// </code>
    /// </summary>
    Implementation,

    /// <summary>
    /// Denotes an association relationship between two elements 
    /// where one element has a reference to another element.
    /// <br />
    /// Example:
    /// 
    /// <code>
    /// struct MyStruct {}
    /// class MyClass 
    /// {
    ///     private MyStruct myStruct;
    ///     public MyStruct MyStructProperty { get; set; }
    /// }
    /// </code>
    /// </summary>
    Association,

    /// <summary>
    /// Denotes an aggregation relationship between two elements
    /// where one element contains another element, but the contained element can exist independently of the container element.
    /// <br />
    /// Example:
    /// 
    /// <code>
    /// class Employee {}
    /// class Department
    /// {
    ///     private List&lt;Employee&gt; employees;
    /// }
    /// </code>
    /// </summary>
    Aggregation,

    /// <summary>
    /// Denotes a composition relationship between two elements
    /// where one element contains another element, and the contained element *cannot* exist independently of the container element.
    /// <br />
    /// Example:
    /// 
    /// <code>
    /// class Engine {}
    /// class Car
    /// {
    ///     private Engine engine;
    /// }
    /// </code>
    /// </summary>
    Composition,

    /// <summary>
    /// Denotes a dependency relationship between two elements
    /// where one element depends on another element, but does not have a direct reference to it.
    /// <br />
    /// 
    /// Example: 
    /// <code>
    /// class MyModel
    /// {
    ///     public string Name { get; set; }
    /// }
    /// class MyProcess 
    /// {
    ///     public void DoSomething(MyModel model)
    ///     {
    ///         Console.WriteLine(model.Name);
    ///     }
    /// }
    /// </code>
    /// </summary>
    Dependency
}

[ExcludeFromCodeCoverage]
public record RelationshipData
{
    /// <summary>
    /// The source element of the relationship.
    /// </summary>
    public string Source { get; set; } = null!;

    /// <summary>
    /// The target element of the relationship.
    /// </summary>
    public string Target { get; set; } = null!;

    /// <summary>
    /// The type of the relationship, represented by the <see cref="RelationshipType"/> enum.
    /// </summary>
    public RelationshipType Type { get; set; }
}