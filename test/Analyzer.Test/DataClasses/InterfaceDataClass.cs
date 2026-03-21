using Analyzer.Models;

namespace Analyzer.Test.DataClasses;

internal sealed class InterfaceDataClass : TypeDataClass
{
    private static readonly InterfaceDataClass _instance = new();

    public static string TestInterfaceName => _instance.TypeName;
    public static Visibility DefaultInterfaceMemberVisibility => _instance.DefaultVisibility;
    public static string EmptyInterfaceSource => _instance.EmptySource;
    public static string SampleInterfaceSource => _instance.SampleSource;
    public static string NamespacedInterfaceSource => _instance.NamespacedSource;
    public static string ImplementedInterfaceSource => _instance.ImplementedSource;
    public static string MultipleImplementedInterfaceSource => $"public {_instance.Keyword} {_instance.TypeName} : {TestInterface}, {TestSecondInterface} {{ }}";

    public override string TypeName => "ITestInterface";
    protected override string Keyword => "interface";
    public override Visibility DefaultVisibility => Visibility.Public;
    public override string SampleSource => $@"
public {Keyword} {TypeName}
{{
    int SampleProperty {{ get; set; }}    

    void SampleMethod();
}}";
}