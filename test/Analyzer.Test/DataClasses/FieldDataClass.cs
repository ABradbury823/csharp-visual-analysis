using Analyzer.Models;

namespace Analyzer.Test.DataClasses;

public class FieldDataClass : TheoryData<int, FieldData>
{
    public static readonly string SampleFieldCode = @"
public class SampleClass
{
    public int PublicField;
    private string _privateField = ""default"";
    protected static readonly double ProtectedStaticReadonlyField = 3.14;
    internal const bool InternalConstField = true;
    string NoAccessModifierField;
}";

    public FieldDataClass()
    {
        Add(0, new FieldData
        {
            Name = "PublicField",
            Type = "int",
            Visibility = Visibility.Public
        });
        Add(1, new FieldData
        {
            Name = "_privateField",
            Type = "string",
            Visibility = Visibility.Private,
            DefaultValue = "\"default\""
        });
        Add(2, new FieldData
        {
            Name = "ProtectedStaticReadonlyField",
            Type = "double",
            Visibility = Visibility.Protected,
            IsStatic = true,
            IsReadOnly = true,
            DefaultValue = "3.14"
        });
        Add(3, new FieldData
        {
            Name = "InternalConstField",
            Type = "bool",
            Visibility = Visibility.Internal,
            IsConstant = true,
            DefaultValue = "true"
        });
        Add(4, new FieldData
        {
            Name = "NoAccessModifierField",
            Type = "string",
            Visibility = Visibility.Private, // default accessibility for class fields is private
        });
    }
}
