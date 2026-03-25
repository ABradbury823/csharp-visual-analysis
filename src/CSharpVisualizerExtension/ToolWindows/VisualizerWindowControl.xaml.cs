using Analyzer.Models;
using CSharpVisualizerExtension.Controls;
using CSharpVisualizerExtension.Services;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CSharpVisualizerExtension.ToolWindows
{
    public partial class VisualizerWindowControl : UserControl
    {
        private readonly IProjectAnalyzerService _projectAnalyzerService;

        public VisualizerWindowControl(IProjectAnalyzerService projectAnalyzerService)
        {
            InitializeComponent();

            _projectAnalyzerService = projectAnalyzerService;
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

            IEnumerable<TypeData> allTypes = result.Classes.Cast<TypeData>()
                .Concat(result.Structs)
                .Concat(result.Interfaces)
                .Concat(result.Enums);

            if (!allTypes.Any())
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

            foreach (var type in allTypes)
            {
                var elementBox = new UmlElementBox
                {
                    Margin = new Thickness(10),
                    MinWidth = 250
                };

                try
                {
                    elementBox.SetElementData(type);
                } catch (ArgumentException aex)
                {
                    // Handle unsupported or invalid type data by displaying an error message in place of the element box
                    var errorText = new TextBlock
                    {
                        Text = $"Error rendering element: {aex.Message}",
                        Foreground = System.Windows.Media.Brushes.Red,
                        Margin = new Thickness(10)
                    };
                    DiagramCanvas.Children.Add(errorText);
                    continue; // Skip rendering this element and move to the next
                }

                DiagramCanvas.Children.Add(elementBox);
            }
        }
    }
}