using Analyzer.Models;

namespace Analyzer.Test.DataClasses;

public class EnumMemberDataClass : TheoryData<int, EnumMemberData>
{
    public static readonly string SampleEnumCode = @"
public enum SampleEnum
{
    FirstValue,
    SecondValue = 2,
    ThirdValue
}";

    public EnumMemberDataClass()
    {
        Add(0, new EnumMemberData
        {
            Name = "FirstValue",
            Value = null
        });
        Add(1, new EnumMemberData
        {
            Name = "SecondValue",
            Value = "2"
        });
        Add(2, new EnumMemberData
        {
            Name = "ThirdValue",
            Value = null
        });
    }
}
