using Analyzer.Models;

namespace Analyzer.Test.DataClasses;

internal sealed class StructDataClass : TypeDataClass
{
    public static readonly StructDataClass Instance = new();

    public override string TypeName => "TestStruct";
    protected override string Keyword => "struct";
    public override Visibility DefaultVisibility => Visibility.Public;
}