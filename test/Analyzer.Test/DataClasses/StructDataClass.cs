using Analyzer.Models;

namespace Analyzer.Test.DataClasses;

internal sealed class StructDataClass : TypeDataClass
{
    private static readonly StructDataClass _instance = new();

    public static string TestStructName => _instance.TypeName;
    public static Visibility DefaultStructMemberVisibility => _instance.DefaultVisibility;
    public static string EmptyStructSource => _instance.EmptySource;
    public static string SampleStructSource => _instance.SampleSource;

    public override string TypeName => "TestStruct";
    protected override string Keyword => "struct";
    public override Visibility DefaultVisibility => Visibility.Public;
}