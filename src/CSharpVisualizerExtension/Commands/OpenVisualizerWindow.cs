using CSharpVisualizerExtension.ToolWindows;

namespace CSharpVisualizerExtension.Commands
{
    [Command(PackageIds.OpenVisualizerWindow)]
    internal sealed class OpenVisualizerWindow : BaseCommand<OpenVisualizerWindow>
    {
        protected override Task ExecuteAsync(OleMenuCmdEventArgs e)
        {
            return VisualizerWindow.ShowAsync();
        }
    }
}
