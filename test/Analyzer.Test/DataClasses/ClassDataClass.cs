using Analyzer.Models;

namespace Analyzer.Test.DataClasses;

internal sealed class ClassDataClass : TypeDataClass
{
    public static readonly ClassDataClass Instance = new();

    public override string TypeName => "TestClass"; 
    protected override string Keyword => "class";
    public override Visibility DefaultVisibility => Visibility.Private;
}