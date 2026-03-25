using Analyzer.Models;

namespace Analyzer.Test.DataClasses;

internal abstract class TypeDataClass
{
    public abstract string TypeName { get; }
    protected abstract string Keyword { get; }
    public virtual Visibility DefaultVisibility { get; } = Visibility.Public;

    public string EmptySource => $"public {Keyword} {TypeName} {{ }}";
    public virtual string SampleSource => $@"
    public {Keyword} {TypeName} 
{{ 
    private int _field; 
    public int Property {{ get; set; }} 
    public void Method() {{ }} 
}}";
    public string NamespacedSource => $"namespace {TestNamespace}; {EmptySource}";

    public static string TestNamespace => "Test.Namespace";
    public static string TestBaseClass => "BaseClass";
    public static string TestInterface => "IInterface";
    public static string TestSecondInterface => "ISecondInterface";

    public string InheritedSource => $"public {Keyword} {TypeName} : {TestBaseClass} {{ }}";
    public string ImplementedSource => $"public {Keyword} {TypeName} : {TestInterface} {{ }}";
    public string InheritedAndImplementedSource => $"public {Keyword} {TypeName} : {TestBaseClass}, {TestInterface}, {TestSecondInterface} {{ }}";
}