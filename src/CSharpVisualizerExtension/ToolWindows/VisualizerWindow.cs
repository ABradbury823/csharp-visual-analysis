using Analyzer.Analyzers;
using Analyzer.Analyzers.Relationships;
using Analyzer.Analyzers.Types;
using Analyzer.Extractors;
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
            var fieldExtractor = new FieldExtractor();
            var propertyExtractor = new PropertyExtractor();
            var methodExtractor = new MethodExtractor();
            var enumMemberExtractor = new EnumMemberExtractor();

            var syntaxAnalyzer = new SyntaxAnalyzer(
                new ClassAnalyzer(fieldExtractor, propertyExtractor, methodExtractor),
                new StructAnalyzer(fieldExtractor, propertyExtractor, methodExtractor),
                new InterfaceAnalyzer(propertyExtractor, methodExtractor),
                new EnumAnalyzer(enumMemberExtractor),
                new RelationshipResolver()
            );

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