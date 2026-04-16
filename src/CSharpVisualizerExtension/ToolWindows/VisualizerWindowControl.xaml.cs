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
        private const double HorizontalPadding = 40;
        private const double VerticalPadding = 40;

#if DEBUG
        private const bool bDebugRendering = true;
#else
        private const bool bDebugRendering = false;
#endif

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
        /// Boxes are measured before positioning so that rows and columns expand to fit content.</remarks>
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

            // Collect all type groups in tier order
            var typeGroups = new List<IReadOnlyList<TypeData>>
            {
                result.Interfaces,
                result.Classes,
                result.Structs,
                result.Enums
            };

            // Create and measure all boxes first
            var allBoxes = CreateAndMeasureBoxes(typeGroups);

            // Calculate column widths and row heights
            var columnWidths = CalculateColumnWidths(allBoxes);
            var rowHeights = CalculateRowHeights(allBoxes);

            // Position boxes on the canvas using measured sizes
            PositionBoxes(allBoxes, columnWidths, rowHeights);

            // Expand canvas to fit content
            double totalWidth = StartX + columnWidths.Sum() + HorizontalPadding;
            double totalHeight = StartY + rowHeights.Sum() + VerticalPadding;
            DiagramCanvas.Width = totalWidth;
            DiagramCanvas.Height = totalHeight;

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

        /// <summary>
        /// Creates UML element boxes for all types, measures them, and returns them 
        /// organized by (row, column) position.
        /// </summary>
        /// <returns>A list of (row, column, box, type) tuples for all successfully created boxes.</returns>
        private List<BoxInfo> CreateAndMeasureBoxes(List<IReadOnlyList<TypeData>> typeGroups)
        {
            var allBoxes = new List<BoxInfo>();
            int currentRow = 0;

            foreach (var types in typeGroups)
            {
                if (types.Count == 0)
                {
                    continue;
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
                        int errorRow = currentRow + (i / MaxColumnsPerRow);

                        DiagramCanvas.Children.Add(errorText);
                        Canvas.SetLeft(errorText, StartX);
                        Canvas.SetTop(errorText, StartY);
                        continue;
                    }

                    int column = i % MaxColumnsPerRow;
                    int row = currentRow + (i / MaxColumnsPerRow);

                    // Measure the box to get DesiredSize
                    box.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));

                    allBoxes.Add(new BoxInfo
                    {
                        Row = row,
                        Column = column,
                        Box = box,
                        Type = type
                    });
                }

                int rowsUsed = (types.Count + MaxColumnsPerRow - 1) / MaxColumnsPerRow;
                currentRow += rowsUsed;
            }

            return allBoxes;
        }

        /// <summary>
        /// Calculates the width of each column based on the widest box in that column,
        /// plus horizontal padding.
        /// </summary>
        private double[] CalculateColumnWidths(List<BoxInfo> allBoxes)
        {
            var columnWidths = new double[MaxColumnsPerRow];

            foreach (var boxInfo in allBoxes)
            {
                double boxWidth = boxInfo.Box.DesiredSize.Width + HorizontalPadding;
                if (boxWidth > columnWidths[boxInfo.Column])
                {
                    columnWidths[boxInfo.Column] = boxWidth;
                }
            }

            return columnWidths;
        }

        /// <summary>
        /// Calculates the height of each row based on the tallest box in that row,
        /// plus vertical padding.
        /// </summary>
        private double[] CalculateRowHeights(List<BoxInfo> allBoxes)
        {
            int maxRow = allBoxes.Count > 0 ? allBoxes.Max(b => b.Row) + 1 : 0;
            var rowHeights = new double[maxRow];

            foreach (var boxInfo in allBoxes)
            {
                double boxHeight = boxInfo.Box.DesiredSize.Height + VerticalPadding;
                if (boxHeight > rowHeights[boxInfo.Row])
                {
                    rowHeights[boxInfo.Row] = boxHeight;
                }
            }

            return rowHeights;
        }

        /// <summary>
        /// Positions all boxes on the canvas using the precomputed column widths and row heights.
        /// </summary>
        private void PositionBoxes(List<BoxInfo> allBoxes, double[] columnWidths, double[] rowHeights)
        {
            foreach (var boxInfo in allBoxes)
            {
                // Sum widths of all preceding columns
                double x = StartX;
                for (int c = 0; c < boxInfo.Column; c++)
                {
                    x += columnWidths[c];
                }

                // Sum heights of all preceding rows
                double y = StartY;
                for (int r = 0; r < boxInfo.Row; r++)
                {
                    y += rowHeights[r];
                }

                DiagramCanvas.Children.Add(boxInfo.Box);
                Canvas.SetLeft(boxInfo.Box, x);
                Canvas.SetTop(boxInfo.Box, y);

                if (!_elementLookup.ContainsKey(boxInfo.Type.FullyQualifiedName))
                {
                    _elementLookup.Add(boxInfo.Type.FullyQualifiedName, boxInfo.Box);
                }
            }
        }

        /// <summary>
        /// Struct to hold a UML element box along with its associated type data and grid position.
        /// </summary>
        private struct BoxInfo
        {
            public UmlElementBox Box { get; set; }
            public TypeData Type { get; set; }
            public int Row { get; set; }
            public int Column { get; set; }
        }
    }
}