using System.Windows;
using System.Windows.Controls;

namespace CSharpVisualizerExtension.ToolWindows
{
    public partial class VisualizerWindowControl : UserControl
    {
        public VisualizerWindowControl()
        {
            InitializeComponent();
        }

        private void AnalyzeButton_Click(object sender, RoutedEventArgs e)
        {
            // TODO: will implement later with JSON loading
            VS.MessageBox.Show("VisualizerWindowControl", "Button clicked");
        }
    }
}