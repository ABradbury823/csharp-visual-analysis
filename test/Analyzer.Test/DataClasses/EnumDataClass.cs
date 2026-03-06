using Analyzer.Models;

namespace Analyzer.Test.DataClasses;

internal sealed class EnumDataClass : TypeDataClass
{
    public static readonly EnumDataClass Instance = new();

    public override string TypeName => "TestEnum";
    protected override string Keyword => "enum";
    public override Visibility DefaultVisibility => Visibility.Public;

    public override string SampleSource => $@"
public {Keyword} {TypeName} 
{{  
    FirstValue = 1,
    SecondValue = 2
}}";
}