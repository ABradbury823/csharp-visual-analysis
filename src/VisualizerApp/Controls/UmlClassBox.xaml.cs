using Analyzer.Models;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace VisualizerApp.Controls
{
    // alias Visibility due to name conflict with System.Windows.Visibility
    using AccessModifier = Analyzer.Models.Visibility;

    /// <summary>
    /// Interaction logic for UmlClassBox.xaml
    /// </summary>
    public partial class UmlClassBox : UserControl
    {
        public UmlClassBox()
        {
            InitializeComponent();
        }

        public void SetClassData(ClassData classData)
        {
            ClassNameText.Text = classData.Name;

            RenderFields(classData.Fields);
            RenderMethods(classData.Methods);
        }

        private void RenderFields(List<FieldData> fields)
        {
            FieldsPanel.Children.Clear();

            if (fields.Count == 0)
            {
                FieldsPanel.Children.Add(CreateMemberText("(no fields)", isPlaceholder: true));
                return;
            }

            foreach (var field in fields)
            {
                string visibility = GetVisibilitySymbol(field.Visibility);
                string modifiers = GetFieldModifiers(field);
                string displayText = $"{visibility} {field.Name} : {field.Type} {{{modifiers}}}";

                var textBlock = CreateMemberText(displayText, field.IsStatic);
                FieldsPanel.Children.Add(textBlock);
            }
        }

        private void RenderMethods(List<MethodData> methods)
        {
            MethodsPanel.Children.Clear();

            if (methods.Count == 0)
            {
                MethodsPanel.Children.Add(CreateMemberText("(no methods)", isPlaceholder: true));
                return;
            }

            foreach (var method in methods)
            {
                string visibility = GetVisibilitySymbol(method.Visibility);
                string parameters = FormatMethodParameters(method.Parameters);
                string displayText = $"{visibility} {method.Name}({parameters})" +
                    // only show return type if it's not void or unknown
                    $"{(method.ReturnType != null && method.ReturnType != "void" ? $" : {method.ReturnType}" : "")}";

                var textBlock = CreateMemberText(displayText, method.IsStatic);
                MethodsPanel.Children.Add(textBlock);
            }
        }

        private TextBlock CreateMemberText(String text, bool isStatic = false, bool isPlaceholder = false)
        {
            var textBlock = new TextBlock
            {
                Text = text,
                FontFamily = new FontFamily("Consolas"),
                FontSize = 12,
                Margin = new Thickness(0, 2, 0, 2)
            };

            if (isStatic)
            {
                textBlock.TextDecorations = TextDecorations.Underline;
            }
            else if (isPlaceholder)
            {
                textBlock.Foreground = Brushes.Gray;
                textBlock.FontStyle = FontStyles.Italic;
            }

            return textBlock;
        }

        private string GetVisibilitySymbol(AccessModifier visibility)
        {
            return visibility switch
            {
                AccessModifier.Public => "+",
                AccessModifier.Private => "-",
                AccessModifier.Protected => "#",
                AccessModifier.Internal => "~",
                _ => "-"
            };
        }

        private string GetFieldModifiers(FieldData field)
        {
            var modifiers = new List<string>();

            if (field.IsStatic) modifiers.Add("static");
            if (field.IsReadOnly) modifiers.Add("readonly");
            if (field.IsConstant) modifiers.Add("const");

            return string.Join(", ", modifiers);
        }

        private string FormatMethodParameters(List<ParameterData> parameters)
        {
            return string.Join(", ", parameters.Select(p =>
                    // name: type, add default value if present
                    $"{p.Name} : {p.Type ?? "unknown"}" +
                    $"{(p.DefaultValue != null ? $" = {p.DefaultValue}" : "")}"
                ));
        }
    }
}
