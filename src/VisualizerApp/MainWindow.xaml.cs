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

            var classDiagrams = SyntaxAnalyzerService.AnalyzeCode(sampleCode);
            RenderClassDiagrams(classDiagrams);
        }

        private void RenderClassDiagrams(List<ClassDiagram> classDiagrams)
        {
            DiagramCanvas.Children.Clear();

            foreach (var classData in classDiagrams)
            {
                var classBox = new UmlClassBox();
                classBox.SetClassData(classData);
                classBox.Margin = new Thickness(10);
                classBox.MinWidth = 250;

                DiagramCanvas.Children.Add(classBox);
            }
        }
    }
}