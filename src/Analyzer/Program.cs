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

    public void DisplayInfo(ConsoleColor color = ConsoleColor.Green)
    {
        // set display color
        Console.ForegroundColor = color;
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

        SyntaxAnalyzerService analyzer = new SyntaxAnalyzerService();
        Console.WriteLine(SyntaxAnalyzerService.AnalyzeCode(programText));
    }
        //    var tree = CSharpSyntaxTree.ParseText(programText);
        //    var root = tree.GetCompilationUnitRoot();

        //    // Analyze the syntax tree
        //    Console.WriteLine($"The tree is a {root.Kind()} node.");
        //    Console.WriteLine($"The tree has {root.Members.Count} elements in it.");
        //    Console.WriteLine($"The tree has {root.Usings.Count} using directives. They are: ");
        //    foreach (var u in root.Usings)
        //    {
        //        Console.WriteLine($"\t{u.Name}");
        //    }

        //    // query for the namespace declaration
        //    // use BaseNamespaceDeclarationSyntax to cover both kinds of namespaces
        //    var namespaceDeclaration = (from ns in root.DescendantNodes()
        //                               .OfType<BaseNamespaceDeclarationSyntax>()
        //                               select ns
        //                               ).FirstOrDefault();

        //    if (namespaceDeclaration == null)
        //    {
        //        Console.WriteLine("No namespace found!");
        //        return;
        //    }

        //    Console.WriteLine($"The first namespace is {namespaceDeclaration.Kind()}.");

        //    // Determine the namespace type
        //    Console.WriteLine($"There are {namespaceDeclaration.Members.Count} members declared in this namespace.");
        //    // demonstrate that the first element of the namespace is *not* a class
        //    Console.WriteLine($"The first member is {namespaceDeclaration.Members[0].Kind()}");

        //    // query for the first class
        //    var firstClass = (from cls in root.DescendantNodes()
        //        .OfType<ClassDeclarationSyntax>()
        //        select cls).FirstOrDefault();

        //    if (firstClass == null)
        //    {
        //        Console.WriteLine("No class found!");
        //        return;
        //    }

        //    // Analyze the class
        //    Console.WriteLine($"The first class is {firstClass.Identifier}");
        //    Console.WriteLine($"There are {firstClass.Members.Count} members declared in the {firstClass.Identifier} class.");

        //    // go into Main method
        //    var methodDeclaration = (from cls in root.DescendantNodes()
        //                            .OfType<MethodDeclarationSyntax>()
        //                            where cls.Identifier.ValueText == "DisplayInfo"
        //                            select cls).FirstOrDefault();
        //    if (methodDeclaration == null)
        //    {
        //        Console.WriteLine("Method 'DisplayInfo' not found!");
        //        return;
        //    }
        //    Console.WriteLine($"The return type of the {methodDeclaration.Identifier} method is {methodDeclaration.ReturnType}.");
        //    Console.WriteLine($"The method has {methodDeclaration.ParameterList.Parameters.Count} parameters.");
        //    foreach (var item in methodDeclaration.ParameterList.Parameters)
        //    {
        //        Console.WriteLine($"The type of the {item.Identifier} parameter is {item.Type}.");
        //    }

        //    Console.WriteLine($"The body text of the {methodDeclaration.Identifier} method follows:");
        //    Console.WriteLine(methodDeclaration.Body?.ToFullString());

        //    // query for arguments
        //    var arguments = from md in root.DescendantNodes()
        //                    .OfType<MethodDeclarationSyntax>()
        //                    where methodDeclaration.Identifier.ValueText == "DisplayInfo"
        //                    select methodDeclaration.ParameterList.Parameters.First();
        //    Console.WriteLine($"Arguments: {arguments.First()}");
        //}
    }
