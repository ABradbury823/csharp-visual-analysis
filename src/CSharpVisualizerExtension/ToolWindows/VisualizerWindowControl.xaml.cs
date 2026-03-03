using Analyzer.Analyzers;
using Analyzer.Extractors;
using Analyzer.Models;
using CSharpVisualizerExtension.Controls;
using CSharpVisualizerExtension.Services;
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

            _projectAnalyzerService = new ProjectAnalyzerService(syntaxAnalyzer);
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage(
            "Usage", 
            "VSTHRD100:Avoid async void methods", 
            Justification = "Event handler method requires void return type. Exceptions are handled in method.")]
        private async void AnalyzeButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // TODO: be able to validate source code files before analysis completes
                //if (!_projectAnalyzerService.ValidateSourceCode(sampleCode))
                //{
                //    await VS.MessageBox.ShowWarningAsync("Invalid Code", "Source code cannot be empty.");
                //    return;
                //}

                var analysisResult = await _projectAnalyzerService.AnalyzeDirectoryAsync("./");

                RenderAnalysisResult(analysisResult);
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
        /// Renders UML element boxes for all types found in the analysis result onto the diagram canvas,
        /// replacing any existing content.
        /// </summary>
        /// <remarks>Elements are rendered in order: classes, structs, interfaces, then enums. 
        /// If the analysis result contains no elements, a placeholder message is displayed instead.</remarks>
        /// <param name="result">The analysis result containing classes, structs, interfaces, and enums to display. Cannot be null.</param>
        private void RenderAnalysisResult(AnalysisResult result)
        {
            DiagramCanvas.Children.Clear();

            bool hasElements = result.Classes.Count > 0
                || result.Structs.Count > 0
                || result.Interfaces.Count > 0
                || result.Enums.Count > 0;

            if (!hasElements)
            {
                var placeholderText = new TextBlock
                {
                    Text = "No elements to display.",
                    FontSize = 14,
                    FontStyle = FontStyles.Italic,
                    Margin = new Thickness(20),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
                DiagramCanvas.Children.Add(placeholderText);
                return;
            }

            foreach (var cd in result.Classes)
            {
                var box = CreateElementBox();
                box.SetClassData(cd);
                DiagramCanvas.Children.Add(box);
            }

            foreach (var sd in result.Structs)
            {
                var box = CreateElementBox();
                box.SetStructData(sd);
                DiagramCanvas.Children.Add(box);
            }

            foreach (var id in result.Interfaces)
            {
                var box = CreateElementBox();
                box.SetInterfaceData(id);
                DiagramCanvas.Children.Add(box);
            }

            foreach (var ed in result.Enums)
            {
                var box = CreateElementBox();
                box.SetEnumData(ed);
                DiagramCanvas.Children.Add(box);
            }
        }

        /// <summary>
        /// Creates a new <see cref="UmlElementBox"/> with consistent default styling.
        /// </summary>
        /// <returns>A new UmlElementBox instance with standard margin and minimum width applied.</returns>
        private UmlElementBox CreateElementBox()
        {
            return new UmlElementBox
            {
                Margin = new Thickness(10),
                MinWidth = 250
            };
        }
    }
}