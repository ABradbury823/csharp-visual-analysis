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
        private const double StartX = 20;
        private const double StartY = 20;
        private const double HorizontalPadding = 40;
        private const double VerticalPadding = 40;
        private readonly Size AvailableSize = new(double.PositiveInfinity, double.PositiveInfinity);

        private const double UmlBoxMinWidth = 250;
        private readonly Thickness UmlBoxMargin = new(10);

        public VisualizerWindowControl(IProjectAnalyzerService projectAnalyzerService)
        {
            InitializeComponent();

            _projectAnalyzerService = projectAnalyzerService;
        }

        protected override void OnInitialized(EventArgs e)
        {
            base.OnInitialized(e);
            
            // Subscribe to solution events to refresh the project list and reset the diagram when solutions are opened or closed
            VS.Events.SolutionEvents.OnAfterOpenSolution += OnSolutionOpened;
            VS.Events.SolutionEvents.OnAfterCloseSolution += OnSolutionClosed;

            // attempt to initialize the window in case a solution is already open when the tool window is created
            _ = InitializeWindowAsync();
        }

        private void OnSolutionOpened(Solution solution)
        {
            _ = InitializeWindowAsync();
        }

        private void OnSolutionClosed()
        {
            ResetWindow();
        }

        /// <summary>
        /// Initializes the window by checking for an open solution, retrieving projects, and populating the project selection combo box.
        /// </summary>
        /// <returns></returns>
        private async Task InitializeWindowAsync()
        {
            // switch to main thread to set UI elements
            await ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync();
            ResetWindow();

            // awaited calls are run on background threads
            
            if(await VS.Solutions.IsOpenAsync() == false)
            {
                Console.WriteLine("No solution is open");
                return;
            }

            var projects = await VS.Solutions.GetAllProjectsAsync();

            // Only get C# projects
            projects = projects.Where(p => p.FullPath.EndsWith(".csproj"));

            if (projects == null || projects.Count() == 0)
            {
                await VS.MessageBox.ShowWarningAsync("There is not a C# project in the solution.",
                    "Class diagram generation will not be available.");
                return;
            }

            // Return to main thread to update UI with project list
            await ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync();

            ProjectComboBox.Items.Clear();

            foreach (var project in projects)
            {
                var comboBoxItem = new ComboBoxItem
                {
                    Content = project.Text,
                    Tag = project
                };
                ProjectComboBox.Items.Add(comboBoxItem);
            }
            ProjectComboBox.SelectedIndex = 0;
            ProjectComboBox.IsEnabled = true;
            ProjectComboBox.ToolTip = "Select a C# project in the current solution to analyze.";

            GenerateButton.IsEnabled = true;
            GenerateButton.ToolTip = "Click to generate UML diagram for the selected C# project.";
        }

        /// <summary>
        /// Reset the contents of the diagram canvas and disable controls, showing placeholder text when no solution or projects are available.
        /// </summary>
        private void ResetWindow()
        {
            DiagramCanvas.Children.Clear();
            _elementLookup.Clear();

            GenerateButton.IsEnabled = false;
            GenerateButton.ToolTip = "No C# projects found in solution. Please open a solution with C# projects to enable diagram generation.";
            
            ProjectComboBox.Items.Clear();
            ProjectComboBox.IsEnabled = false;
            ProjectComboBox.ToolTip = "No C# projects found in solution. Please open a solution with C# projects to select a project for analysis.";

            var placeholderComboBoxItem = new ComboBoxItem
            {
                Content = "No C# projects found in solution",
                IsEnabled = false
            };
            ProjectComboBox.Items.Add(placeholderComboBoxItem);
            ProjectComboBox.SelectedIndex = 0;
        }

        private async void GenerateButton_Click(object sender, RoutedEventArgs e)
        {
            // make sure solution is open before trying to analyze
            if(await VS.Solutions.IsOpenAsync() == false)
            {
                await VS.MessageBox.ShowErrorAsync("No Solution Open", "Please open a solution before generating the diagram.");
                return;
            }

            try
            {
                // extract the project's directory from its full path and analyze it to get all types and relationships for the diagram
                var selectedProject = (ProjectComboBox.SelectedItem as ComboBoxItem)?.Tag as Project;
                if (selectedProject == null)
                {
                    await VS.MessageBox.ShowErrorAsync("No Project Selected",
                        "Please select a valid project before generating the diagram.");
                }

                var projectDirectory = System.IO.Path.GetDirectoryName(selectedProject.FullPath);
                var analysisResult = await _projectAnalyzerService.AnalyzeDirectoryAsync(projectDirectory);

                RenderAnalysisResult(analysisResult);
            }
            catch (System.IO.DirectoryNotFoundException dnex)
            {
                await VS.MessageBox.ShowErrorAsync("Invalid Path", dnex.Message);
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
                    Margin = UmlBoxMargin,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
                DiagramCanvas.Children.Add(placeholderText);
                Canvas.SetLeft(placeholderText, StartX);
                Canvas.SetTop(placeholderText, StartY);
                return;
            }

            // Use graph layout to compute positions
            var typeList = allTypes.ToList();
            var positions = GraphLayoutEngine.ComputeLayout(typeList, result.Relationships);
            var typeLookup = typeList.ToDictionary(t => t.FullyQualifiedName);

            // Create and measure all boxes with graph-assigned positions
            var allBoxes = new List<BoxInfo>();
            foreach (var kvp in positions)
            {
                if (!typeLookup.TryGetValue(kvp.Key, out TypeData type))
                {
                    continue;
                }

                var box = new UmlElementBox
                {
                    Margin = UmlBoxMargin,
                    MinWidth = UmlBoxMinWidth
                };
                box.SetElementData(type);
                box.Measure(AvailableSize);

                allBoxes.Add(new BoxInfo
                {
                    Row = kvp.Value.Row,
                    Column = kvp.Value.Column,
                    Box = box,
                    Type = type
                });
            }

            var columnWidths = CalculateColumnWidths(allBoxes);
            var rowHeights = CalculateRowHeights(allBoxes);

            PositionBoxes(allBoxes, columnWidths, rowHeights);

            // Expand canvas to fit content
            double totalWidth = StartX + columnWidths.Sum() + HorizontalPadding;
            double totalHeight = StartY + rowHeights.Sum() + VerticalPadding;
            DiagramCanvas.Width = totalWidth;
            DiagramCanvas.Height = totalHeight;

            DiagramCanvas.UpdateLayout();

#if DEBUG
            foreach (var box in _elementLookup.Values)
            {
                box.DrawDebugConnectionPoints(DiagramCanvas);
            }
#endif

            RelationshipArrowRenderer.RenderRelationships(
                DiagramCanvas,
                result.Relationships,
                _elementLookup);
        }

        /// <summary>
        /// Calculates the width of each column based on the widest box in that column,
        /// plus horizontal padding.
        /// </summary>
        private double[] CalculateColumnWidths(List<BoxInfo> allBoxes)
        {
            int maxCol = allBoxes.Count > 0 ? allBoxes.Max(b => b.Column) + 1 : 0;
            var columnWidths = new double[maxCol];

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