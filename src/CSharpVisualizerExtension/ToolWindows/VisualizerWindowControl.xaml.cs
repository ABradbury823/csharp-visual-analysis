using Analyzer.Models;
using CSharpVisualizerExtension.Controls;
using CSharpVisualizerExtension.Rendering;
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
        private readonly Dictionary<string, UmlElementBox> _elementLookup = [];

        private const int MaxColumnsPerRow = 4;
        private const double StartX = 20;
        private const double StartY = 20;
        private const double HorizontalSpacing = 300;
        private const double VerticalSpacing = 250;

        private const bool bDebugRendering = true;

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
        /// <remarks>Elements are rendered in order: interfaces, classes, structs, then enums. 
        /// If the analysis result contains no elements, a placeholder message is displayed instead.</remarks>
        /// <param name="result">The analysis result containing classes, structs, interfaces, and enums to display. Cannot be null.</param>
        private void RenderAnalysisResult(AnalysisResult result)
        {
            DiagramCanvas.Children.Clear();
            _elementLookup.Clear();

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
                Canvas.SetLeft(placeholderText, StartX);
                Canvas.SetTop(placeholderText, StartY);
                return;
            }

            int currentRow = 0;

            // Tier 1: Interfaces
            currentRow += RenderTypeGroup(result.Interfaces, currentRow);

            // Tier 2: Classes
            currentRow += RenderTypeGroup(result.Classes, currentRow);

            // Tier 3: Structs
            currentRow += RenderTypeGroup(result.Structs, currentRow);

            // Tier 4: Enums
            currentRow += RenderTypeGroup(result.Enums, currentRow);

            // expand canvas size for scrollable area
            int maxRows = currentRow == 0 ? 1 : currentRow;
            DiagramCanvas.Width = StartX + (MaxColumnsPerRow * HorizontalSpacing) + 100;
            DiagramCanvas.Height = StartY + (maxRows * VerticalSpacing) + 100;

            // Force layout pass so ActualWidth/ActualHeight are available for connection points
            DiagramCanvas.UpdateLayout();

            if (bDebugRendering)
            {
                foreach (var box in _elementLookup.Values)
                {
                    box.DrawDebugConnectionPoints(DiagramCanvas);
                }
            }

            RelationshipArrowRenderer.RenderRelationships(
                DiagramCanvas,
                result.Relationships,
                _elementLookup);
        }

        private int RenderTypeGroup(IReadOnlyList<TypeData> types,  int startRow)
        {
            if (types.Count == 0)
            {
                return 0;
            }

            for (int i = 0; i < types.Count; i++)
            {
                var type = types[i];
                var box = new UmlElementBox
                {
                    Margin = new Thickness(10),
                    MinWidth = 250
                };

                try
                {
                    box.SetElementData(type);
                }
                catch (ArgumentException aex)
                {
                    var errorText = new TextBlock
                    {
                        Text = $"Error rendering element: {aex.Message}",
                        Foreground = System.Windows.Media.Brushes.Red,
                        Margin = new Thickness(10)
                    };

                    int errorColumn = i % MaxColumnsPerRow;
                    int errorRow = startRow + (i / MaxColumnsPerRow);

                    DiagramCanvas.Children.Add(errorText);
                    Canvas.SetLeft(errorText, StartX + (errorColumn * HorizontalSpacing));
                    Canvas.SetTop(errorText, StartY + (errorRow * VerticalSpacing));
                    continue;
                }

                int column = i % MaxColumnsPerRow;
                int row = startRow + (i / MaxColumnsPerRow);

                DiagramCanvas.Children.Add(box);
                Canvas.SetLeft(box, StartX + (column * HorizontalSpacing));
                Canvas.SetTop(box, StartY + (row * VerticalSpacing));

                if(!_elementLookup.ContainsKey(type.FullyQualifiedName))
                {
                    _elementLookup.Add(type.FullyQualifiedName, box);
                }
            }

            int rowsUsed = (types.Count + MaxColumnsPerRow - 1) / MaxColumnsPerRow;
            return rowsUsed;
        }
    }
}