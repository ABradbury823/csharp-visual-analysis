namespace Analyzer.Test.DataClasses;

internal static class EnumDataClass
{
    public static readonly string TestEnumName = "TestEnum";
    public static readonly string EmptyEnumSource = $"public enum {TestEnumName} {{ }}";
    public static readonly string SampleEnumSource = $@"
public enum {TestEnumName} 
{{  
    FirstValue = 1,
    SecondValue = 2
}}";
}