using Analyzer.Models;

namespace Analyzer.Test.DataClasses;

internal abstract class TypeDataClass
{
    public abstract string TypeName { get; }
    protected abstract string Keyword { get; }
    public virtual Visibility DefaultVisibility { get; } = Visibility.Public;

    public string EmptySource => $"public {Keyword} {TypeName} {{ }}";
    public virtual string SampleSource => $@"
    public {Keyword} {TypeName} 
{{ 
    private int _field; 
    public int Property {{ get; set; }} 
    public void Method() {{ }} 
}}";
}