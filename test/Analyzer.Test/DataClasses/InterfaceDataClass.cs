using Analyzer.Models;

namespace Analyzer.Test.DataClasses;

internal sealed class InterfaceDataClass : TypeDataClass
{           
    public static readonly InterfaceDataClass Instance = new();

    public override string TypeName => "ITestInterface";
    protected override string Keyword => "interface";
    public override Visibility DefaultVisibility => Visibility.Public;
}