using Analyzer.Models;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace CSharpVisualizerExtension.Controls
{
    // alias Visibility due to name conflict with System.Windows.Visibility
    using AccessModifier = Analyzer.Models.Visibility;

    /// <summary>
    /// Distinguishes between different types of UML elements that can be displayed 
    /// in the UML diagram, such as classes, interfaces, structs, and enums.
    /// </summary>
    public enum UmlElementKind
    {
        Class,
        Interface,
        Struct,
        Enum
    }

    /// <summary>
    /// Interaction logic for UmlElementBox.xaml
    /// </summary>
    public partial class UmlElementBox : UserControl
    {
        public UmlElementBox()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Updates the UI to display the specified class data, including its name, fields, and methods.
        /// </summary>
        /// <param name="classData">The class data to display. Must not be null.</param>
        public void SetClassData(ClassData classData)
        {
            ClassNameText.Text = classData.Name;

            RenderFields(classData.Fields);
            RenderMethods(classData.Methods);
        }

        /// <summary>
        /// Renders the specified collection of fields in the fields panel, displaying each field's name, visibility,
        /// type, and modifiers.
        /// </summary>
        /// <remarks>If the list is empty, a placeholder indicating that there are no fields is shown.
        /// Existing field entries in the panel are cleared before rendering the new set.</remarks>
        /// <param name="fields">A list of field metadata objects to display. Cannot be null.</param>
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

        /// <summary>
        /// Renders the list of methods in the methods panel, displaying each method's signature and visibility.
        /// </summary>
        /// <remarks>If the list is empty, a placeholder indicating that no methods are available is
        /// shown. This method clears any previously rendered methods before displaying the new list.</remarks>
        /// <param name="methods">A list of method metadata objects to display. Cannot be null.</param>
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

        /// <summary>
        /// Creates a new TextBlock representing a member name, with optional formatting for static or placeholder
        /// members.
        /// </summary>
        /// <remarks>If both isStatic and isPlaceholder are true, only the static formatting is applied.
        /// The TextBlock uses a monospace font and a standard font size for consistency.</remarks>
        /// <param name="text">The text to display in the TextBlock.</param>
        /// <param name="isStatic">true to format the text as a static member (underlined); otherwise, false.</param>
        /// <param name="isPlaceholder">true to format the text as a placeholder (italic and gray); otherwise, false.</param>
        /// <returns>A TextBlock configured to display the specified text with formatting based on the provided options.</returns>
        private TextBlock CreateMemberText(string text, bool isStatic = false, bool isPlaceholder = false)
        {
            var textBlock = new TextBlock
            {
                Text = text,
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

        /// <summary>
        /// Returns the UML symbol that represents the specified access modifier.
        /// </summary>
        /// <param name="visibility">The access modifier for which to retrieve the corresponding UML visibility symbol.</param>
        /// <returns>A string containing the UML symbol for the specified access modifier: "+" for public, "-" for private, "#"
        /// for protected, and "~" for internal. Returns "-" for unrecognized values.</returns>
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

        /// <summary>
        /// Returns a comma-separated list of modifiers that apply to the specified field.
        /// </summary>
        /// <param name="field">The field for which to retrieve the applicable modifiers.</param>
        /// <returns>A comma-separated string containing the modifiers for the field, such as "static", "readonly", or "const".
        /// Returns an empty string if the field has no modifiers.</returns>
        private string GetFieldModifiers(FieldData field)
        {
            var modifiers = new List<string>();

            if (field.IsStatic) modifiers.Add("static");
            if (field.IsReadOnly) modifiers.Add("readonly");
            if (field.IsConstant) modifiers.Add("const");

            return string.Join(", ", modifiers);
        }

        /// <summary>
        /// Formats a list of method parameters into a single string representation suitable for display.
        /// </summary>
        /// <param name="parameters">A list of <see cref="ParameterData"/> objects representing the parameters to format. Each object should
        /// specify the parameter name, type, and optionally a default value.</param>
        /// <returns>A comma-separated string where each parameter is represented as 'name : type' and includes a default value
        /// assignment if specified. Returns an empty string if the list is empty.</returns>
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
