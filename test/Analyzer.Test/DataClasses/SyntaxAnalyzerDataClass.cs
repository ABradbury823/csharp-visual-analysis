using Analyzer.Models;

namespace Analyzer.Test.DataClasses;

public class SyntaxAnalyzerDataClass : TheoryData<int, AnalysisResult>
{
    public static readonly string SampleCode = @"
public class MyClass
{
    public int MyProperty { get; set; }
}
public struct MyStruct
{
    public int MyField;
}
public interface IMyInterface
{
    void MyMethod();
}
public enum MyEnum
{
    Value1,
    Value2 = 2
}";

    public SyntaxAnalyzerDataClass()
    {
        Add(0, new AnalysisResult
        {
            Classes = [new ClassData
            {
                Name = "MyClass",
                Properties = [new PropertyData
                {
                    Name = "MyProperty",
                    Type = "int",
                    Visibility = Visibility.Public,
                    Accessors = [new AccessorData
                    {
                        Type = AccessorType.Get,
                        Visibility = Visibility.Public
                    }, new AccessorData
                    {
                        Type = AccessorType.Set,
                        Visibility = Visibility.Public
                    }]
                }]
            }],
            Structs = [new StructData
            {
                Name = "MyStruct",
                Fields = [new FieldData
                {
                    Name = "MyField",
                    Type = "int",
                    Visibility = Visibility.Public
                }]
            }],
            Interfaces = [new InterfaceData
            {
                Name = "IMyInterface",
                Methods = [new MethodData
                {
                    Name = "MyMethod",
                    ReturnType = "void",
                    Visibility = Visibility.Public
                }]
            }],
            Enums = [new EnumData
            {
                Name = "MyEnum",
                Members = [new EnumMemberData
                {
                    Name = "Value1"
                }, new EnumMemberData
                {
                    Name = "Value2",
                    Value = "2"
                }]
            }]
        });
    }
}
