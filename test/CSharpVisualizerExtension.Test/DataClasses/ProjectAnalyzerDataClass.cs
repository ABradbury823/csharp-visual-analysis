using Analyzer.Models;

namespace CSharpVisualizerExtension.Test.DataClasses;

internal class ProjectAnalyzerDataClass : TheoryData<string, AnalysisResult>
{
    public ProjectAnalyzerDataClass()
    {
        Add("SampleClass.cs", new AnalysisResult
        {
            Classes = [new ClassData 
            { 
                Name = "SampleClass", 
                Fields = 
                [
                    new FieldData 
                    { 
                        Name = "_id", 
                        Type = "int", 
                        Visibility = Visibility.Private 
                    }
                ], 
                Properties = 
                [
                    new PropertyData 
                    { 
                        Name = "Name", 
                        Type = "string", 
                        Visibility = Visibility.Public, 
                        Accessors =
                        [
                            new AccessorData 
                            { 
                                Type = AccessorType.Get, 
                                Visibility = Visibility.Public 
                            },
                            new AccessorData 
                            { 
                                Type = AccessorType.Set, 
                                Visibility = Visibility.Public
                            }
                        ]
                    }
                ], 
                Methods = 
                [
                    new MethodData 
                    { 
                        Name = "DoWork", 
                        ReturnType = "void", 
                        Visibility = Visibility.Public,
                        Parameters = []
                    }
                ] 
            }]
        });
        Add("SampleStruct.cs", new AnalysisResult
        {
            Structs = 
            [
                new StructData 
                { 
                    Name = "SampleStruct", 
                    Fields = 
                    [
                        new FieldData 
                        { 
                            Name = "x", 
                            Type = "int",
                            Visibility = Visibility.Public
                        },
                        new FieldData 
                        { 
                            Name = "y", 
                            Type = "int",
                            Visibility = Visibility.Public
                        },
                        new FieldData 
                        { 
                            Name = "z", 
                            Type = "int",
                            Visibility = Visibility.Public
                        },
                        new FieldData 
                        { 
                            Name = "w", 
                            Type = "int",
                            Visibility = Visibility.Public
                        }
                    ], 
                    Properties = [], 
                    Methods = 
                    [
                        new MethodData 
                        { 
                            Name = "DoSomething", 
                            ReturnType = "void", 
                            Visibility = Visibility.Public,
                            Parameters = []
                        }
                    ] 
                }
            ]
        });
        Add("SubFolder/SampleInterface.cs", new AnalysisResult
        {
            Interfaces = 
            [
                new InterfaceData 
                { 
                    Name = "ISampleInterface", 
                    Properties = [], 
                    Methods = 
                    [
                        new MethodData{
                            Name = "Execute",
                            ReturnType = "void",
                            Visibility = Visibility.Public,
                            Parameters = []
                        }
                    ] 
                }
            ]
        });
        Add("SampleEnum.cs", new AnalysisResult
        {
            Enums = 
            [
                new EnumData 
                { 
                    Name = "SampleEnum", 
                    Members = 
                    [
                        new EnumMemberData
                        {
                            Name = "None"
                        },
                        new EnumMemberData
                        {
                            Name = "Active",
                            Value = "1"
                        },
                        new EnumMemberData
                        {
                            Name = "Inactive",
                            Value = "2"
                        }
                    ] 
                }
            ]
        });
    }
}
