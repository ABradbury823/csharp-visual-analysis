namespace TestData;

public struct SampleStruct
{
    int x; int y; int z; int w;

    void DoSomething() {  x++; y++; z++; w++; }
    void UseDependency(SampleClass sampleClass) { sampleClass.DoWork(); }
}