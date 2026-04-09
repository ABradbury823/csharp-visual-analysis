using Analyzer.Models;

namespace Analyzer.Analyzers.Relationships.Extractors;

public static class TypeReferenceCollector
{
    public static HashSet<string> CollectFromMembers(
        List<FieldData> fields,
        List<PropertyData> properties,
        List<MethodData> methods)
    {
        var types = new HashSet<string>();

        foreach (var field in fields)
            types.Add(field.Type);

        foreach (var property in properties)
            types.Add(property.Type);

        foreach (var method in methods)
        {
            if (!string.IsNullOrEmpty(method.ReturnType))
                types.Add(method.ReturnType);

            foreach (var parameter in method.Parameters)
            {
                if (!string.IsNullOrEmpty(parameter.Type))
                    types.Add(parameter.Type);
            }
        }

        return types;
    }

    public static HashSet<string> CollectFromInterfaceMembers(
        List<PropertyData> properties,
        List<MethodData> methods)
    {
        return CollectFromMembers([], properties, methods);
    }
}