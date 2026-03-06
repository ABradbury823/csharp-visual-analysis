using Analyzer.Models;

namespace Analyzer.Test.DataClasses;

internal static class InterfaceDataClass
{
    public static readonly string TestInterfaceName = "ITestInterface";
    public static readonly string EmptyInterfaceSource = $"public interface {TestInterfaceName} {{ }}";
    public static readonly string SampleInterfaceSource = $@"
public interface {TestInterfaceName} 
{{ 
    private int _field; 
    public int Property {{ get; set; }} 
    public void Method() {{ }} 
}}";

    public static readonly Visibility DefaultVisibility = Visibility.Public;
}