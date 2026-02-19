using CSharpVisualizerExtension.Services;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;

namespace CSharpVisualizerExtension.ToolWindows
{
    public partial class VisualizerWindowControl : UserControl
    {
        private readonly ProjectAnalyzerService _projectAnalyzerService;

        public VisualizerWindowControl()
        {
            InitializeComponent();
            _projectAnalyzerService = new ProjectAnalyzerService();
        }

        [SuppressMessage(
            "Usage", 
            "VSTHRD100:Avoid async void methods", 
            Justification = "Event handler method requires void return type. Exceptions are handled in method.")]
        private async void AnalyzeButton_Click(object sender, RoutedEventArgs e)
        {
            // TODO: will move over to loading a project/solution instead of analyzing hardcoded code

            const string sampleCode = @"using System;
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
        Console.ForegroundColor = color;
        Console.WriteLine($""Manufacturer: {Manufacturer}"");
        Console.WriteLine($""Car Name: {Year} {Make} {Model}"");
        Console.WriteLine(""Additional specs:"");
        Console.WriteLine($""Number of Wheels: {NumberOfWheels}"");
        Console.WriteLine($""- Type: {Type}"");
    }
}";

            try
            {
                var classData = _projectAnalyzerService.AnalyzeCode(sampleCode);

                var message = $"Found {classData.Count} class(es):\n";
                foreach (var cls in classData)
                {
                    message += $"- {cls.Name} ({cls.Methods.Count} methods, {cls.Fields.Count} fields)\n";
                }

                await VS.MessageBox.ShowAsync("Analysis Results", message);
            }
            catch (System.Exception ex)
            {
                await VS.MessageBox.ShowErrorAsync("Analysis Failed", ex.Message);
            }
        }
    }
}