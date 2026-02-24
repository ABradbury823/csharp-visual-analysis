using Analyzer.Models;

namespace Analyzer.Test.DataClasses;

public class PropertyDataClass : TheoryData<int, PropertyData>
{
    public static readonly string SamplePropertyCode = @"
public class SampleClass
{
    public int PublicProperty { get; set; }
    private string PrivateProperty { get; }
    protected static double ProtectedStaticProperty { get; private set; }
    internal bool InternalProperty { get; init; }
    string NoAccessModifierProperty { get; set; } = ""default"";
    int ExpressionBodiedProperty => 42;
}";

    public PropertyDataClass()
    {
        Add(0, new PropertyData
        {
            Name = "PublicProperty",
            Type = "int",
            Visibility = Visibility.Public,
            Accessors =
            [
                // default visibility for accessors is the same as the property if not explicitly specified
                new() { Type = AccessorType.Get, Visibility = Visibility.Public },
                new() { Type = AccessorType.Set, Visibility = Visibility.Public }
            ],
            DefaultValue = null
        });
        Add(1, new PropertyData
        {
            Name = "PrivateProperty",
            Type = "string",
            Visibility = Visibility.Private,
            Accessors =
            [
                new() { Type = AccessorType.Get, Visibility = Visibility.Private }
            ],
            DefaultValue = null
        });
        Add(2, new PropertyData
        {
            Name = "ProtectedStaticProperty",
            Type = "double",
            Visibility = Visibility.Protected,
            IsStatic = true,
            Accessors =
            [
                new() { Type = AccessorType.Get, Visibility = Visibility.Protected },
                // explicitly specified accessor visibility overrides property visibility
                new() { Type = AccessorType.Set, Visibility = Visibility.Private }
            ],
            DefaultValue = null
        });
        Add(3, new PropertyData
        {
            Name = "InternalProperty",
            Type = "bool",
            Visibility = Visibility.Internal,
            Accessors =
            [
                new() { Type = AccessorType.Get, Visibility = Visibility.Internal },
                new() { Type = AccessorType.Init, Visibility = Visibility.Internal }
            ],
            DefaultValue = null
        });
        Add(4, new PropertyData
        {
            Name = "NoAccessModifierProperty",
            Type = "string",
            Visibility = Visibility.Private, // default accessibility for class members is private
            Accessors =
            [
                new() { Type = AccessorType.Get, Visibility = Visibility.Private },
                new() { Type = AccessorType.Set, Visibility = Visibility.Private }
            ],
            DefaultValue = "\"default\""
        });
        Add(5, new PropertyData
        {
            Name = "ExpressionBodiedProperty",
            Type = "int",
            Visibility = Visibility.Private,
            Accessors =
            [
                // expression-bodied properties only have a getter, and it has the same visibility as the property
                new() { Type = AccessorType.Get, Visibility = Visibility.Private }
            ],
            DefaultValue = null
        });
    }
}
