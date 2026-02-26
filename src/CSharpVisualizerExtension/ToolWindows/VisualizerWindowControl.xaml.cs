using Analyzer.Analyzers;
using Analyzer.Extractors;
using Analyzer.Models;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace CSharpVisualizerExtension.ToolWindows
{
    public partial class VisualizerWindowControl : UserControl
    {
        private readonly Services.ProjectAnalyzerService _projectAnalyzerService;

        public VisualizerWindowControl()
        {
            InitializeComponent();

            // TODO: extract this initialization to a different part of the codebase?

            var fieldExtractor = new FieldExtractor();
            var propertyExtractor = new PropertyExtractor();
            var methodExtractor = new MethodExtractor();
            var enumMemberExtractor = new EnumMemberExtractor();

            var syntaxAnalyzer = new SyntaxAnalyzer(
                new ClassAnalyzer(fieldExtractor, propertyExtractor, methodExtractor),
                new StructAnalyzer(fieldExtractor, propertyExtractor, methodExtractor),
                new InterfaceAnalyzer(propertyExtractor, methodExtractor),
                new EnumAnalyzer(enumMemberExtractor));


            _projectAnalyzerService = new Services.ProjectAnalyzerService(syntaxAnalyzer);
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage(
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
                if (!_projectAnalyzerService.ValidateSourceCode(sampleCode))
                {
                    await VS.MessageBox.ShowWarningAsync("Invalid Code", "Source code cannot be empty.");
                    return;
                }

                // TODO: change to file/directory analysis instead of hardcoded code analysis
                var analysisResult = _projectAnalyzerService.AnalyzeCode(sampleCode);

                RenderClassData(analysisResult.Classes);
            }
            catch (System.IO.IOException iex)
            {
                await VS.MessageBox.ShowErrorAsync("Analysis Failed", iex.Message);
            }
            catch (Exception ex)
            {
                await VS.MessageBox.ShowErrorAsync("An unexpected error occurred during analysis.", ex.Message);
            }
        }

        /// <summary>
        /// Renders UML class boxes for the specified class data collection onto the diagram canvas, replacing any
        /// existing content.
        /// </summary>
        /// <remarks>Each item in the collection is rendered as a separate UML class box. Existing diagram
        /// elements are cleared before rendering the new class data.</remarks>
        /// <param name="classData">A list of ClassData objects representing the classes to display. Cannot be null.</param>
        private void RenderClassData(List<ClassData> classData)
        {
            DiagramCanvas.Children.Clear();

            if(classData == null || classData.Count == 0)
            {
                var placeholderText = new TextBlock
                {
                    Text = "No class data to display.",
                    FontSize = 14,
                    FontStyle = FontStyles.Italic,
                    Margin = new Thickness(20),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
                DiagramCanvas.Children.Add(placeholderText);
                return;
            }

            foreach (var cd in classData)
            {
                var classBox = new Controls.UmlClassBox();
                classBox.SetClassData(cd);
                classBox.Margin = new Thickness(10);
                classBox.MinWidth = 250;

                DiagramCanvas.Children.Add(classBox);
            }
        }
    }
}