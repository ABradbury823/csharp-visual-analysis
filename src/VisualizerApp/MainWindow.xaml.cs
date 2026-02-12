using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Analyzer;
using Analyzer.Models;
using VisualizerApp.Controls;

namespace VisualizerApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly SyntaxAnalyzerService _analyzer;

        public MainWindow()
        {
            InitializeComponent();
            _analyzer = new SyntaxAnalyzerService();
        }

        private void AnalyzeButton_Click(object sender, RoutedEventArgs e)
        {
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

            var classData = SyntaxAnalyzerService.AnalyzeCode(sampleCode);
            RenderClassData(classData);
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

            foreach (var cd in classData)
            {
                var classBox = new UmlClassBox();
                classBox.SetClassData(cd);
                classBox.Margin = new Thickness(10);
                classBox.MinWidth = 250;

                DiagramCanvas.Children.Add(classBox);
            }
        }
    }
}