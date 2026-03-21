using Analyzer.Models;

namespace Analyzer.Test.DataClasses;

internal sealed class StructDataClass : TypeDataClass
{
    private static readonly StructDataClass _instance = new();

    public static string TestStructName => _instance.TypeName;
    public static Visibility DefaultStructMemberVisibility => _instance.DefaultVisibility;
    public static string EmptyStructSource => _instance.EmptySource;
    public static string SampleStructSource => _instance.SampleSource;
    public static string NamespacedStructSource => _instance.NamespacedSource;
    public static string ImplementedStructSource => _instance.ImplementedSource;
    public static string MultipleImplementedStructSource => $"public {_instance.Keyword} {_instance.TypeName} : {TestInterface}, {TestSecondInterface} {{ }}";

    public override string TypeName => "TestStruct";
    protected override string Keyword => "struct";
    public override Visibility DefaultVisibility => Visibility.Public;
}