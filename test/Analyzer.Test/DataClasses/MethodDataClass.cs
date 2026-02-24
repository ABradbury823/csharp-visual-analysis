using Analyzer.Models;

namespace Analyzer.Test.DataClasses;

public class MethodDataClass : TheoryData<int, MethodData>
{
    public static readonly string SampleMethodCode = @"
public class SampleClass
{
    public virtual int PublicVirutalMethod() => 0;
    public static void StaticMethod() { }
    private string PrivateMethod(int param) => ""private"";
    protected override void ProtectedOverrideMethod() { }
    internal abstract void InternalAbstractMethod();
    void NoAccessModifierMethod(int defaultValue = 0) { }
    public void MethodWithParams(params string[] args, int anotherParam = 0) { }
    private void MethodWithRefAndOut(ref int refParam, out string outParam) { outParam = ""out""; }
}";

    public MethodDataClass()
    {
        Add(0, new MethodData
        {
            Name = "PublicVirutalMethod",
            ReturnType = "int",
            Visibility = Visibility.Public,
            IsStatic = false,
            IsVirtual = true,
            IsAbstract = false,
            Parameters =
            [
                // no parameters
            ]
        });
        Add(1, new MethodData
        {
            Name = "StaticMethod",
            ReturnType = "void",
            Visibility = Visibility.Public,
            IsStatic = true,
            IsVirtual = false,
            IsAbstract = false,
            Parameters =
            [
                // no parameters
            ]
        });
        Add(2, new MethodData
        {
            Name = "PrivateMethod",
            ReturnType = "string",
            Visibility = Visibility.Private,
            Parameters =
                [
                    new ParameterData
                    {
                        Name = "param",
                        Type = "int"
                    }
                ]
        });
        Add(3, new MethodData
        {
            Name = "ProtectedOverrideMethod",
                ReturnType = "void",
                Visibility = Visibility.Protected,
                IsOverride = true,
                Parameters =
                [
                    // no parameters
                ]
            }
        );
        Add(4, new MethodData
        {
            Name = "InternalAbstractMethod",
            ReturnType = "void",
            Visibility = Visibility.Internal,
            IsAbstract = true,
            Parameters =
            [
                // no parameters
            ]
        });
        Add(5, new MethodData
        {
            Name = "NoAccessModifierMethod",
            ReturnType = "void",
            Visibility = Visibility.Private, // default accessibility for class members is private
            Parameters =
            [
                new ParameterData
                {
                    Name = "defaultValue",
                    Type = "int",
                    DefaultValue = "0",
                    IsOptional = true
                }
            ]
        });
        Add(6, new MethodData
        {
            Name = "MethodWithParams",
            ReturnType = "void",
            Visibility = Visibility.Public,
            IsStatic = false,
            IsVirtual = false,
            IsAbstract = false,
            Parameters =
            [
                new ParameterData
                {
                    Name = "args",
                    Type = "string[]"
                },
                new ParameterData
                {
                    Name = "anotherParam",
                    Type = "int",
                    DefaultValue = "0",
                    IsOptional = true
                }
            ]
        });
        Add(7, new MethodData
        {
            Name = "MethodWithRefAndOut",
            ReturnType = "void",
            Visibility = Visibility.Private,
            IsStatic = false,
            IsVirtual = false,
            IsAbstract = false,
            Parameters =
            [
                new ParameterData
                {
                    Name = "refParam",
                    Type = "int",
                    IsRef = true
                },
                new ParameterData
                {
                    Name = "outParam",
                    Type = "string",
                    IsOut = true
                }
            ]
        });
    }
}
