using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;

namespace CSharpVisualizerExtension
{
    /// <summary>
    /// Interaction logic for CSharpVisualizerToolWindowControl.
    /// </summary>
    public partial class CSharpVisualizerToolWindowControl : UserControl
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CSharpVisualizerToolWindowControl"/> class.
        /// </summary>
        public CSharpVisualizerToolWindowControl()
        {
            this.InitializeComponent();
        }

        /// <summary>
        /// Handles click on the button by displaying a message box.
        /// </summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="e">The event args.</param>
        private void Button1_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                string.Format(System.Globalization.CultureInfo.CurrentUICulture, "Invoked '{0}'", this.ToString()),
                "CSharpVisualizerToolWindow");
        }
    }
}