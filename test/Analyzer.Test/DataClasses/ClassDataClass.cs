using Analyzer.Models;

namespace Analyzer.Test.DataClasses;

internal static class ClassDataClass
{
    public static readonly string TestClassName = "TestClass";
    public static readonly string EmptyClassSource = $"public class {TestClassName} {{ }}";
    public static readonly string SampleClassSource = $@"
public class {TestClassName} 
{{ 
    private int _field; 
    public int Property {{ get; set; }} 
    public void Method() {{ }} 
}}";

    public static readonly Visibility DefaultVisibility = Visibility.Private;
}