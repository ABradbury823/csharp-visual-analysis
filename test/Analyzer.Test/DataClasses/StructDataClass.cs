using Analyzer.Models;

namespace Analyzer.Test.DataClasses;

internal static class StructDataClass
{
    public static readonly string TestStructName = "TestStruct";
    public static readonly string EmptyStructSource = $"public struct {TestStructName} {{ }}";
    public static readonly string SampleStructSource = $@"
public struct {TestStructName} 
{{ 
    private int _field; 
    public int Property {{ get; set; }} 
    public void Method() {{ }} 
}}";

    public static readonly Visibility DefaultVisibility = Visibility.Public;
}