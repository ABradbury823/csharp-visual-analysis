using Analyzer.Models;

namespace Analyzer.Test.DataClasses;

internal sealed class EnumDataClass : TypeDataClass
{
    private static readonly EnumDataClass _instance = new();

    public static string TestEnumName => _instance.TypeName;
    public static string EmptyEnumSource => _instance.EmptySource;
    public static string SampleEnumSource => _instance.SampleSource;
    public static string NamespacedEnumSource => _instance.NamespacedSource;

    public override string TypeName => "TestEnum";
    protected override string Keyword => "enum";
    public override string SampleSource => $@"
public {Keyword} {TypeName} 
{{  
    FirstValue = 1,
    SecondValue = 2
}}";
}