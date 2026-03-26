using Analyzer.Analyzers;
using CSharpVisualizerExtension.Services;
using Microsoft.VisualStudio.Imaging;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace CSharpVisualizerExtension.ToolWindows
{
    public class VisualizerWindow : BaseToolWindow<VisualizerWindow>
    {
        public override string GetTitle(int toolWindowId) => "C# Project Visualizer";

        public override Type PaneType => typeof(Pane);

        public override Task<FrameworkElement> CreateAsync(int toolWindowId, CancellationToken cancellationToken)
        {
            var projectAnalyzerService = CreateProjectAnalyzerService();
            return Task.FromResult<FrameworkElement>(new VisualizerWindowControl(projectAnalyzerService));
        }

        private IProjectAnalyzerService CreateProjectAnalyzerService()
        {
            var syntaxAnalyzer = new SyntaxAnalyzer();

            return new ProjectAnalyzerService(syntaxAnalyzer);
        }

        [Guid("c917e704-6841-46fa-9b07-7f080aab579c")]
        internal class Pane : ToolkitToolWindowPane
        {
            public Pane()
            {
                BitmapImageMoniker = KnownMonikers.Diagram;
            }
        }
    }
}