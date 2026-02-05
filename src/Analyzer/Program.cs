using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Analyzer;

public class Program
{
    // note: there is a difference in the syntax tree when using
    //      namespace <name>; - file-scoped namespace
    //      namespace <name> { } - Namespace declaration
    const string programText =
@"using System;
using System.Collections;
using System.Linq;
using System.Text;

namespace CoolCarz;

public enum CarType
{
    Sedan,
    Coupe,
    Hatchback,
    SUV,
    Truck,
    Convertible
}

public class Car
{
    private static readonly string Manufacturer = ""CoolCarz Motors."";

    public const int NumberOfWheels = 4;

    public string Make { get; private set; }
    public string Model { get; private set; }
    public int Year { get; private set; }
    public CarType Type { get; private set; }

    public Car(string make, string model, int year, CarType type)
    {
        Make = make;
        Model = model;
        Year = year;
        Type = type;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($""Manufacturer: {Manufacturer}"");
        Console.WriteLine($""Car Name: {Year} {Make} {Model}"");
        Console.WriteLine(""Additional specs:"")
        console.WriteLine($""Number of Wheels: {NumberOfWheels}"");
        Console.WriteLine($""- Type: {Type}"");
    }

    public static Car CreateDefaultCar()
    {
        return new Car(""Toyota"", ""Corolla"", 2020);
    }
}";

    public static void Main(string[] args)
    {
        Console.WriteLine("Hello from Analyzer!\n");
        
        var tree = CSharpSyntaxTree.ParseText(programText);
        var root = tree.GetCompilationUnitRoot();

        // Analyze the syntax tree
        Console.WriteLine($"The tree is a {root.Kind()} node.");
        Console.WriteLine($"The tree has {root.Members.Count} elements in it.");
        Console.WriteLine($"The tree has {root.Usings.Count} using directives. They are: ");
        foreach (var u in root.Usings)
        {
            Console.WriteLine($"\t{u.Name}");
        }

        // traverse to the first member
        var firstMember = root.Members[0];
        Console.WriteLine($"The first member is {firstMember.Kind()}.");

        // investigate the Hello World namespace
        // use BaseNamespaceDeclarationSyntax to cover both kinds of namespaces
        if (firstMember is not BaseNamespaceDeclarationSyntax helloWorldNamespace) return;

        // Determine the namespace type
        Console.WriteLine($"There are {helloWorldNamespace.Members.Count} members declared in this namespace.");
        Console.WriteLine($"The first member is a {helloWorldNamespace.Members[0].Kind()}");

        // analyze the Program class
        var programClass = helloWorldNamespace.Members[0] as ClassDeclarationSyntax;
        if (programClass == null) return;
        Console.WriteLine($"There are {programClass.Members.Count} members declared in the {programClass.Identifier} class.");
        Console.WriteLine($"The first member is a {programClass.Members[0].Kind()}");

        // go into Main method
        var mainMethod = programClass.Members[0] as MethodDeclarationSyntax;
        if (mainMethod == null) return;
        Console.WriteLine($"The return type of the {mainMethod.Identifier} method is {mainMethod.ReturnType}.");
        Console.WriteLine($"The method has {mainMethod.ParameterList.Parameters.Count} parameters.");
        foreach (var item in mainMethod.ParameterList.Parameters)
        {
            Console.WriteLine($"The type of the {item.Identifier} parameter is {item.Type}.");
        }

        Console.WriteLine($"The body text of the {mainMethod?.Identifier} method follows:");
        Console.WriteLine(mainMethod?.Body?.ToFullString());
    }
}
