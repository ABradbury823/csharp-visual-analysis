using Analyzer.Models;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;

namespace CSharpVisualizerExtension.Controls
{
    // alias Visibility due to name conflict with System.Windows.Visibility
    using AccessModifier = Analyzer.Models.Visibility;

    /// <summary>
    /// Specifies the side of a UML element box where a connection (association, inheritance, etc.) can be attached in the diagram.
    /// </summary>
    public enum ConnectionSide
    {
        Top,
        Bottom,
        Left,
        Right,
        TopLeft,
        TopRight,
        BottomLeft,
        BottomRight
    }

    /// <summary>
    /// Distinguishes between different types of UML elements that can be displayed 
    /// in the UML diagram, such as classes, interfaces, structs, and enums.
    /// </summary>
    public enum UmlElementKind
    {
        Class,
        Interface,
        Struct,
        Enum,
        Unsupported
    }

    /// <summary>
    /// Interaction logic for UmlElementBox.xaml
    /// </summary>
    public partial class UmlElementBox : UserControl
    {
        private const double TextSize = 12;
        private const double TextMargin = 2;

        private const double DebugConnectionPointRadius = 4;
        private const double DebugConnectionPointStrokeThickness = 1;

        public UmlElementBox()
        {
            InitializeComponent();
        }

        // TODO: does not currently display properties, but could be added in the future by adding a new section for properties and rendering them similarly to fields and methods

        /// <summary>
        /// Updates the UI to display the specified type data, determining the appropriate UML element kind (class, interface, struct, or enum)
        /// based on the runtime type of the provided data and configuring the display accordingly.
        /// Creates an error display if the type data kind is not recognized or supported.
        /// </summary>
        /// <param name="typeData">The type data to display. Must not be null.</param>
        public void SetElementData(TypeData typeData)
        {
            switch (typeData)
            {
                case ClassData cd:
                    ConfigureElement(UmlElementKind.Class, cd.Name, fields: cd.Fields, properties: cd.Properties, methods: cd.Methods);
                    break;
                case StructData sd:
                    ConfigureElement(UmlElementKind.Struct, sd.Name, fields: sd.Fields, properties: sd.Properties, methods: sd.Methods);
                    break;
                case InterfaceData id:
                    ConfigureElement(UmlElementKind.Interface, id.Name, properties: id.Properties, methods: id.Methods);
                    break;
                case EnumData ed:
                    ConfigureElement(UmlElementKind.Enum, ed.Name, enumMembers: ed.Members);
                    break;
                default:
                    ConfigureElement(UmlElementKind.Unsupported, typeData.Name, typeName: typeData.TypeKind);
                    break;  
            }
        }

        public Point GetConnectionPoint(ConnectionSide side)
        {
            double left = Canvas.GetLeft(this);
            double top = Canvas.GetTop(this);

            if (double.IsNaN(left)) left = 0;
            if (double.IsNaN(top)) top = 0;

            // Account for margin and border offset
            left += Margin.Left + (border.BorderThickness.Left / 2);
            top += Margin.Top + (border.BorderThickness.Top / 2);

            double width = ActualWidth - border.BorderThickness.Right;
            double height = ActualHeight - border.BorderThickness.Bottom;

            double centerX = left + (width / 2);
            double centerY = top + (height / 2);

            return side switch
            {
                ConnectionSide.Top => new Point(centerX, top),
                ConnectionSide.Bottom => new Point(centerX, top + height),
                ConnectionSide.Left => new Point(left, centerY),
                ConnectionSide.Right => new Point(left + width, centerY),
                ConnectionSide.TopLeft => new Point(left, top),
                ConnectionSide.TopRight => new Point(left + width, top),
                ConnectionSide.BottomLeft => new Point(left, top + height),
                ConnectionSide.BottomRight => new Point(left + width, top + height),
                _ => new Point(centerX, centerY) // default to center if unknown side
            };
        }

        /// <summary>
        /// Helper method to configure the UI elements based on the specified UML element kind and its associated data, such as fields, methods, or enum members.
        /// </summary>
        /// <param name="kind">The kind of UML element to display.</param>
        /// <param name="name">The name of the UML element.</param>
        /// <param name="typeName">The type name to display for unsupported elements. Should be null for supported kinds.</param>
        /// <param name="fields">A list of <see cref="FieldData"/> objects representing the fields of the UML element.</param>
        /// <param name="properties">A list of <see cref="PropertyData"/> objects representing the properties of the UML element.</param>
        /// <param name="methods">A list of <see cref="MethodData"/> objects representing the methods of the UML element.</param>
        /// <param name="enumMembers">A list of <see cref="EnumMemberData"/> objects representing the enum members of the UML element.</param>
        /// <remarks>If the UmlElementKind is Unsupported, an &lt;&lt;unsupported&gt;&gt; element is created.</remarks>
        private void ConfigureElement(
            UmlElementKind kind,
            string name,
            string typeName = null,
            List<FieldData> fields = null,
            List<PropertyData> properties = null,
            List<MethodData> methods = null,
            List<EnumMemberData> enumMembers = null)
        {
            ElementNameText.Text = name;
            SetStereotype(kind);

            if (kind == UmlElementKind.Unsupported)
            {
                ElementNameText.Foreground = Brushes.Red;
                RenderUnsupported(typeName);
                return;
            }

            if (fields != null)
            {
                FieldsSection.Visibility = System.Windows.Visibility.Visible;
                RenderFields(fields);
            }
            else
            {
                FieldsSection.Visibility = System.Windows.Visibility.Collapsed;
            }

            if (properties != null)
            {
                PropertiesSection.Visibility = System.Windows.Visibility.Visible;
                RenderProperties(properties);
            }
            else
            {
                PropertiesSection.Visibility = System.Windows.Visibility.Collapsed;
            }

            if (methods != null)
            {
                MethodsSection.Visibility = System.Windows.Visibility.Visible;
                RenderMethods(methods);
            }
            else
            {
                MethodsSection.Visibility = System.Windows.Visibility.Collapsed;
            }

            if (enumMembers != null)
            {
                EnumMembersSection.Visibility = System.Windows.Visibility.Visible;
                RenderEnumMembers(enumMembers);
            }
            else
            {
                EnumMembersSection.Visibility = System.Windows.Visibility.Collapsed;
            }
        }

        /// <summary>
        /// Sets the stereotype text based on the specified UML element kind, using standard UML notation for interfaces, structs, and enums.
        /// </summary>
        /// <remarks>For classes, no stereotype is applied. The stereotype text block is shown or hidden based on whether a stereotype is applicable to the given kind.</remarks>
        /// <param name="kind">The kind of UML element for which to set the stereotype.</param>
        private void SetStereotype(UmlElementKind kind)
        {
            var stereotype = kind switch
            {
                UmlElementKind.Interface => "«interface»",
                UmlElementKind.Struct => "«struct»",
                UmlElementKind.Enum => "«enum»",
                UmlElementKind.Unsupported => "«unsupported»",
                _ => string.Empty
            };
            StereotypeText.Text = stereotype;
            StereotypeText.Visibility = string.IsNullOrEmpty(stereotype) ?
                System.Windows.Visibility.Collapsed :
                System.Windows.Visibility.Visible;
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
                var visibility = GetVisibilitySymbol(field.Visibility);
                var modifiers = GetFieldModifiers(field);
                if (!string.IsNullOrEmpty(modifiers))
                {
                    modifiers = $" {{{modifiers}}}";
                }
                var defaultValue = string.IsNullOrEmpty(field.DefaultValue) ? "" : $" = {field.DefaultValue}";
                var displayText = $"{visibility} {field.Name} : {field.Type}{defaultValue} {modifiers}";

                var textBlock = CreateMemberText(displayText, field.IsStatic);
                FieldsPanel.Children.Add(textBlock);
            }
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

            if (field.IsReadOnly) modifiers.Add("readonly");
            if (field.IsConstant) modifiers.Add("const");

            return string.Join(", ", modifiers);
        }

        /// <summary>
        /// Renders the specified collection of properties in the properties panel, displaying each property's name, visibility,
        /// accessors, type, and default value (if available).
        /// </summary>
        /// <param name="properties">A list of property metadata objects to display. Cannot be null.</param>
        private void RenderProperties(List<PropertyData> properties)
        {
            PropertiesPanel.Children.Clear();

            if (properties.Count == 0)
            {
                PropertiesPanel.Children.Add(CreateMemberText("(no properties)", isPlaceholder: true));
                return;
            }

            foreach (var property in properties)
            {
                var visibility = GetVisibilitySymbol(property.Visibility);
                var accessors = FormatPropertyAccessors(property.Accessors);
                // format: + <<accessors>> Name : Type[ = DefaultValue]
                var displayText = $"{visibility} {accessors} {property.Name} : {property.Type}" +
                    $"{(string.IsNullOrEmpty(property.DefaultValue) ? "" : $" = {property.DefaultValue}")}";
                var textBlock = CreateMemberText(displayText, property.IsStatic);
                PropertiesPanel.Children.Add(textBlock);
            }
        }

        /// <summary>
        /// Formats a list of property accessors into a single string representation suitable for display.
        /// </summary>
        /// <param name="accessors">A list of <see cref="AccessorData"/> objects representing the accessors to format. Each object should
        /// specify the accessor type and visibility.</param>
        /// <returns>A string representation of the accessors in the format &lt;&lt;[visibility] get [visibility] set ...&gt;&gt;. 
        /// Returns an empty string if the list is empty.</returns>
        private string FormatPropertyAccessors(List<AccessorData> accessors)
        {
            // format: <<[visibility] get>> <<[visibility] set ...>>
            var accessorString = string.Join(" ", accessors.Select(a =>
            {
                var accessorSymbol = a.Type switch
                {
                    AccessorType.Get => "get",
                    AccessorType.Set => "set",
                    AccessorType.Init => "init",
                    _ => "unknown"
                };
                var visibility = GetVisibilitySymbol(a.Visibility);
                return $"<<{visibility} {accessorSymbol}>>";
            }));
            return accessorString;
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
                var visibility = GetVisibilitySymbol(method.Visibility);
                var parameters = FormatMethodParameters(method.Parameters);
                var displayText = $"{visibility} {method.Name}({parameters})" +
                    // only show return type if it's not void or unknown
                    $"{(method.ReturnType != null && method.ReturnType != "void" ? $" : {method.ReturnType}" : "")}";

                var textBlock = CreateMemberText(displayText, method.IsStatic);
                MethodsPanel.Children.Add(textBlock);
            }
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
                    $"{(p.DefaultValue != null ? $" = {p.DefaultValue}" : "")}"));
        }

        /// <summary>
        /// Renders the list of enum members in the enum members panel, displaying each member's name and value (if available).
        /// </summary>
        /// <remarks>If the list is empty, a placeholder indicating that no enum members are available is
        /// shown. This method clears any previously rendered enum members before displaying the new list.</remarks>
        /// <param name="enumMembers">A list of <see cref="EnumMemberData"/> objects representing the enum members to display.</param>
        private void RenderEnumMembers(List<EnumMemberData> enumMembers)
        {
            EnumMembersPanel.Children.Clear();

            if (enumMembers.Count == 0)
            {
                EnumMembersPanel.Children.Add(CreateMemberText("(no members)", isPlaceholder: true));
                return;
            }

            foreach (var member in enumMembers)
            {
                var value = string.IsNullOrEmpty(member.Value) ? "" : $" = {member.Value}";
                var displayText = member.Name + value;
                var textBlock = CreateMemberText(displayText);
                EnumMembersPanel.Children.Add(textBlock);
            }
        }

        /// <summary>
        /// Displays an error message in the header section indicating that the specified element type is not supported.
        /// </summary>
        /// <param name="typeName">The name of the unsupported element type to display in the error message. Cannot be null.</param>
        private void RenderUnsupported(string typeName)
        {
            var message = $"Unsupported element type: {typeName}";
            var textBlock = CreateMemberText(message, isError: true);
            HeaderSection.Children.Add(textBlock);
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
        private TextBlock CreateMemberText(string text, bool isStatic = false, bool isPlaceholder = false, bool isError = false)
        {
            var textBlock = new TextBlock
            {
                Text = text,
                FontSize = TextSize,
                Margin = new Thickness(0, TextMargin, 0, TextMargin)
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
            else if (isError)
            {
                border.BorderBrush = Brushes.Red;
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
        /// DEBUG: Draws small circles at all four connection points on the specified canvas.
        /// </summary>
        /// <param name="canvas">The parent canvas to draw debug indicators on.</param>
        public void DrawDebugConnectionPoints(Canvas canvas)
        {
            foreach (ConnectionSide side in Enum.GetValues(typeof(ConnectionSide)))
            {
                var point = GetConnectionPoint(side);
                var circle = new Ellipse
                {
                    Width = DebugConnectionPointRadius * 2,
                    Height = DebugConnectionPointRadius * 2,
                    Fill = Brushes.Yellow,
                    Stroke = Brushes.LightGray,
                    StrokeThickness = DebugConnectionPointStrokeThickness,
                    IsHitTestVisible = false
                };

                canvas.Children.Add(circle);
                Canvas.SetLeft(circle, point.X - DebugConnectionPointRadius);
                Canvas.SetTop(circle, point.Y - DebugConnectionPointRadius);
            }
        }
    }
}