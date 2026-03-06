using Analyzer.Models;

namespace Analyzer.Test.DataClasses;

internal sealed class ClassDataClass : TypeDataClass
{
    private static readonly ClassDataClass _instance = new();

    public static string TestClassName => _instance.TypeName;
    public static Visibility DefaultClassMemberVisibility => _instance.DefaultVisibility;
    public static string EmptyClassSource => _instance.EmptySource;
    public static string SampleClassSource => _instance.SampleSource;

    public override string TypeName => "TestClass";
    protected override string Keyword => "class";
    public override Visibility DefaultVisibility => Visibility.Private;
}