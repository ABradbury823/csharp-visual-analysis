using Analyzer.Models;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace CSharpVisualizerExtension.Rendering
{
    /// <summary>
    /// Renders a UML relationship arrow (line + arrowhead) directly onto a parent canvas.
    /// </summary>
    public static class RelationshipArrow
    {
        private const double ArrowStrokeThickness = 1.5;
        private const double ArrowHeadSize = 12;
        private static readonly Brush ArrowColor = SystemColors.WindowFrameBrush;
        private static readonly Brush ArrowFillColorHollow = SystemColors.InactiveBorderBrush;
        private static readonly Brush ArrowFillColorFilled = SystemColors.ActiveBorderBrush;

        /// <summary>
        /// Draws a relationship arrow on the specified canvas between the start and end points.
        /// </summary>
        /// <param name="canvas">The canvas to draw on.</param>
        /// <param name="start">The starting point (source).</param>
        /// <param name="end">The ending point (target).</param>
        /// <param name="relationshipType">The type of relationship to visualize.</param>
        public static void Draw(Canvas canvas, Point start, Point end, RelationshipType relationshipType, bool drawBehindBoxes = true)
        {
            var arrowStyle = GetArrowStyle(relationshipType);

            var line = new Line
            {
                X1 = start.X,
                Y1 = start.Y,
                X2 = end.X,
                Y2 = end.Y,
                Stroke = ArrowColor,
                StrokeThickness = ArrowStrokeThickness,
                StrokeDashArray = arrowStyle.StrokeDashArray,
                IsHitTestVisible = false
            };
            if (drawBehindBoxes)
            {
                Panel.SetZIndex(line, -1); // Ensure lines are behind other elements
            }
            canvas.Children.Add(line);

            double angle = Math.Atan2(end.Y - start.Y, end.X - start.X);
            DrawArrowhead(canvas, end, angle, arrowStyle.ArrowheadStyle);
        }

        private static ArrowStyle GetArrowStyle(RelationshipType relationshipType)
        {
            return relationshipType switch
            {
                RelationshipType.Inheritance => new ArrowStyle { StrokeDashArray = null, ArrowheadStyle = ArrowheadStyle.HollowTriangle },
                RelationshipType.Implementation => new ArrowStyle { StrokeDashArray = [4, 2], ArrowheadStyle = ArrowheadStyle.HollowTriangle },
                RelationshipType.Dependency => new ArrowStyle { StrokeDashArray = [4, 2], ArrowheadStyle = ArrowheadStyle.OpenArrow },
                RelationshipType.Association => new ArrowStyle { StrokeDashArray = null, ArrowheadStyle = ArrowheadStyle.OpenArrow },
                RelationshipType.Aggregation => new ArrowStyle { StrokeDashArray = null, ArrowheadStyle = ArrowheadStyle.HollowDiamond },
                RelationshipType.Composition => new ArrowStyle { StrokeDashArray = null, ArrowheadStyle = ArrowheadStyle.FilledDiamond },
                _ => new ArrowStyle { StrokeDashArray = null, ArrowheadStyle = ArrowheadStyle.OpenArrow }
            };
        }

        private static void DrawArrowhead(Canvas canvas, Point tip, double angle, ArrowheadStyle style)
        {
            switch (style)
            {
                case ArrowheadStyle.HollowTriangle:
                    DrawHollowTriangle(canvas, tip, angle);
                    break;
                case ArrowheadStyle.OpenArrow:
                    DrawOpenArrow(canvas, tip, angle);
                    break;
                case ArrowheadStyle.HollowDiamond:
                    DrawHollowDiamond(canvas, tip, angle);
                    break;
                case ArrowheadStyle.FilledDiamond:
                    DrawFilledDiamond(canvas, tip, angle);
                    break;
            }
        }

        private static void DrawHollowTriangle(Canvas canvas, Point tip, double angle)
        {
            var triangle = new Polygon
            {
                Points = new PointCollection
                {
                    tip,
                    new Point(
                        tip.X - ArrowHeadSize * Math.Cos(angle - Math.PI / 6),
                        tip.Y - ArrowHeadSize * Math.Sin(angle - Math.PI / 6)),
                    new Point(
                        tip.X - ArrowHeadSize * Math.Cos(angle + Math.PI / 6),
                        tip.Y - ArrowHeadSize * Math.Sin(angle + Math.PI / 6))
                },
                Stroke = ArrowColor,
                StrokeThickness = 1.5,
                Fill = ArrowFillColorHollow,
                IsHitTestVisible = false
            };
            canvas.Children.Add(triangle);
        }

        private static void DrawOpenArrow(Canvas canvas, Point tip, double angle)
        {
            var line1 = new Line
            {
                X1 = tip.X,
                Y1 = tip.Y,
                X2 = tip.X - ArrowHeadSize * Math.Cos(angle - Math.PI / 6),
                Y2 = tip.Y - ArrowHeadSize * Math.Sin(angle - Math.PI / 6),
                Stroke = ArrowColor,
                StrokeThickness = ArrowStrokeThickness,
                IsHitTestVisible = false
            };
            var line2 = new Line
            {
                X1 = tip.X,
                Y1 = tip.Y,
                X2 = tip.X - ArrowHeadSize * Math.Cos(angle + Math.PI / 6),
                Y2 = tip.Y - ArrowHeadSize * Math.Sin(angle + Math.PI / 6),
                Stroke = ArrowColor,
                StrokeThickness = ArrowStrokeThickness,
                IsHitTestVisible = false
            };
            canvas.Children.Add(line1);
            canvas.Children.Add(line2);
        }

        private static void DrawHollowDiamond(Canvas canvas, Point tip, double angle)
        {
            var halfSize = ArrowHeadSize / 2;
            var diamond = new Polygon
            {
                Points = new PointCollection
                {
                    tip,
                    new Point(
                        tip.X - halfSize * Math.Cos(angle - Math.PI / 2),
                        tip.Y - halfSize * Math.Sin(angle - Math.PI / 2)),
                    new Point(
                        tip.X - ArrowHeadSize * Math.Cos(angle),
                        tip.Y - ArrowHeadSize * Math.Sin(angle)),
                    new Point(
                        tip.X - halfSize * Math.Cos(angle + Math.PI / 2),
                        tip.Y - halfSize * Math.Sin(angle + Math.PI / 2))
                },
                Stroke = ArrowColor,
                StrokeThickness = ArrowStrokeThickness,
                Fill = ArrowFillColorHollow,
                IsHitTestVisible = false
            };
            canvas.Children.Add(diamond);
        }

        private static void DrawFilledDiamond(Canvas canvas, Point tip, double angle)
        {
            var halfSize = ArrowHeadSize / 2;
            var diamond = new Polygon
            {
                Points = new PointCollection
                {
                    tip,
                    new Point(
                        tip.X - halfSize * Math.Cos(angle - Math.PI / 2),
                        tip.Y - halfSize * Math.Sin(angle - Math.PI / 2)),
                    new Point(
                        tip.X - ArrowHeadSize * Math.Cos(angle),
                        tip.Y - ArrowHeadSize * Math.Sin(angle)),
                    new Point(
                        tip.X - halfSize * Math.Cos(angle + Math.PI / 2),
                        tip.Y - halfSize * Math.Sin(angle + Math.PI / 2))
                },
                Stroke = ArrowColor,
                StrokeThickness = ArrowStrokeThickness,
                Fill = ArrowFillColorFilled,
                IsHitTestVisible = false
            };
            canvas.Children.Add(diamond);
        }

        private enum ArrowheadStyle
        {
            HollowTriangle,
            OpenArrow,
            HollowDiamond,
            FilledDiamond
        }

        private readonly struct ArrowStyle
        {
            public DoubleCollection StrokeDashArray { get; init; }
            public ArrowheadStyle ArrowheadStyle { get; init; }
        }
    }
}