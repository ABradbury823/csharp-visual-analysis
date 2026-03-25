using Analyzer.Models;

namespace Analyzer.Test.DataClasses;

internal sealed class ClassDataClass : TypeDataClass
{
    private static readonly ClassDataClass _instance = new();

    public static string TestClassName => _instance.TypeName;
    public static Visibility DefaultClassMemberVisibility => _instance.DefaultVisibility;
    public static string EmptyClassSource => _instance.EmptySource;
    public static string SampleClassSource => _instance.SampleSource;
    public static string NamespacedClassSource => _instance.NamespacedSource;
    public static string InheritedClassSource => _instance.InheritedSource;
    public static string ImplementedClassSource => _instance.ImplementedSource;
    public static string InheritedAndImplementedClassSource => _instance.InheritedAndImplementedSource;

    public override string TypeName => "TestClass";
    protected override string Keyword => "class";
    public override Visibility DefaultVisibility => Visibility.Private;
}