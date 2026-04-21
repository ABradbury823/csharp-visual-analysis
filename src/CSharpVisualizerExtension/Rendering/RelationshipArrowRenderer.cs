using Analyzer.Models;
using CSharpVisualizerExtension.Controls;
using System.Collections.Generic;
using System.Windows.Controls;

namespace CSharpVisualizerExtension.Rendering
{
    /// <summary>
    /// Renders relationship arrows onto a canvas by looking up source and target 
    /// UML element boxes and drawing styled arrows between their connection points.
    /// </summary>
    public static class RelationshipArrowRenderer
    {
        // Threshold for diagonal vs straight connections
        const double DiagonalThreshold = 22.5;

        /// <summary>
        /// Renders arrows for all relationships onto the specified canvas.
        /// Source and target elements are resolved from the element lookup dictionary.
        /// Relationships referencing unknown elements are silently skipped.
        /// </summary>
        /// <param name="canvas">The canvas to draw arrows on.</param>
        /// <param name="relationships">The relationships to render.</param>
        /// <param name="elementLookup">Dictionary mapping fully qualified type names to their UML element boxes.</param>
        public static void RenderRelationships(
            Canvas canvas,
            IEnumerable<RelationshipData> relationships,
            Dictionary<string, UmlElementBox> elementLookup)
        {
            foreach (var relationship in relationships)
            {
                if (!elementLookup.TryGetValue(relationship.Source, out var sourceBox) ||
                    !elementLookup.TryGetValue(relationship.Target, out var targetBox))
                {
                    continue; // Skip if source or target not found
                }

                var connection = DetermineConnectionSides(sourceBox, targetBox);

                var start = sourceBox.GetConnectionPoint(connection.SourceSide);
                var end = targetBox.GetConnectionPoint(connection.TargetSide);

                RelationshipArrow.Draw(canvas, start, end, relationship.Type);
            }
        }

        /// <summary>
        /// Determines the best connection sides for drawing an arrow between two elements
        /// based on their relative positions on the canvas.
        /// </summary>
        /// <param name="source">The source element box.</param>
        /// <param name="target">The target element box.</param>
        /// <returns>A tuple of the source and target connection sides.</returns>
        private static Connection DetermineConnectionSides(
            UmlElementBox source,
            UmlElementBox target)
        {
            double sourceLeft = Canvas.GetLeft(source);
            double sourceTop = Canvas.GetTop(source);
            double targetLeft = Canvas.GetLeft(target);
            double targetTop = Canvas.GetTop(target);

            // Handle NaN values
            if (double.IsNaN(sourceLeft)) sourceLeft = 0;
            if (double.IsNaN(sourceTop)) sourceTop = 0;
            if (double.IsNaN(targetLeft)) targetLeft = 0;
            if (double.IsNaN(targetTop)) targetTop = 0;

            double sourceCenterX = sourceLeft + (source.ActualWidth / 2);
            double sourceCenterY = sourceTop + (source.ActualHeight / 2);
            double targetCenterX = targetLeft + (target.ActualWidth / 2);
            double targetCenterY = targetTop + (target.ActualHeight / 2);

            double deltaX = targetCenterX - sourceCenterX;
            double deltaY = targetCenterY - sourceCenterY;
            double absDeltaX = Math.Abs(deltaX);
            double absDeltaY = Math.Abs(deltaY);

            // Calculate angle in degrees (clockwise winding due to WPF coordinate system)
            // 0 = right, 90 = down, 180 = left, 270 = up
            double angle = Math.Atan2(deltaY, deltaX) * (180.0 / Math.PI);
            if (angle < 0)
            {
                angle += 360;
            }

            // Check if connection is primarily diagonal
            bool isDiagonal =
                IsNearAngle(angle, 45, DiagonalThreshold) ||   // Bottom-right
                IsNearAngle(angle, 135, DiagonalThreshold) ||  // Bottom-left
                IsNearAngle(angle, 225, DiagonalThreshold) ||  // Top-left
                IsNearAngle(angle, 315, DiagonalThreshold);    // Top-right

            if (isDiagonal)
            {
                // Use corner connection points for diagonal connections
                if (angle >= 315 || angle < 45)
                {
                    // Right side (top-right or bottom-right depending on vertical offset)
                    return new Connection
                    {
                        SourceSide = deltaY < 0 ? ConnectionSide.TopRight : ConnectionSide.BottomRight,
                        TargetSide = deltaY < 0 ? ConnectionSide.BottomLeft : ConnectionSide.TopLeft
                    };
                }
                else if (angle >= 45 && angle < 135)
                {
                    // Bottom side (bottom-right or bottom-left depending on horizontal offset)
                    return new Connection
                    {
                        SourceSide = deltaX > 0 ? ConnectionSide.BottomRight : ConnectionSide.BottomLeft,
                        TargetSide = deltaX > 0 ? ConnectionSide.TopLeft : ConnectionSide.TopRight
                    };
                }
                else if (angle >= 135 && angle < 225)
                {
                    // Left side (bottom-left or top-left depending on vertical offset)
                    return new Connection
                    {
                        SourceSide = deltaY > 0 ? ConnectionSide.BottomLeft : ConnectionSide.TopLeft,
                        TargetSide = deltaY > 0 ? ConnectionSide.TopRight : ConnectionSide.BottomRight
                    };
                }
                else // 225 <= angle < 315
                {
                    // Top side (top-left or top-right depending on horizontal offset)
                    return new Connection
                    {
                        SourceSide = deltaX < 0 ? ConnectionSide.TopLeft : ConnectionSide.TopRight,
                        TargetSide = deltaX < 0 ? ConnectionSide.BottomRight : ConnectionSide.BottomLeft
                    };
                }
            }

            // Use center points for non-diagonal connections

            // top-botom connection if vertical offset is greater than horizontal
            if (absDeltaY >= absDeltaX)
            {
                var isSourceAbove = sourceCenterY < targetCenterY;

                return new Connection
                {
                    SourceSide = isSourceAbove ? ConnectionSide.Bottom : ConnectionSide.Top,
                    TargetSide = isSourceAbove ? ConnectionSide.Top : ConnectionSide.Bottom
                };
            }

            // left-right connection if horizontal offset is greater than vertical
            var isSourceLeft = sourceCenterX < targetCenterX;
            return new Connection
            {
                SourceSide = isSourceLeft ? ConnectionSide.Right : ConnectionSide.Left,
                TargetSide = isSourceLeft ? ConnectionSide.Left : ConnectionSide.Right
            };
        }

        /// <summary>
        /// Checks if an angle is within a threshold of a target angle.
        /// </summary>
        /// <param name="angle">The angle to check (0-360 degrees).</param>
        /// <param name="targetAngle">The target angle to compare against.</param>
        /// <param name="threshold">The allowed deviation in degrees.</param>
        /// <returns>True if the angle is within the threshold of the target angle.</returns>
        private static bool IsNearAngle(double angle, double targetAngle, double threshold)
        {
            double diff = Math.Abs(angle - targetAngle);
            // Handle wrap-around at 0/360 degrees
            if (diff > 180)
            {
                diff = 360 - diff;
            }
            return diff <= threshold;
        }

        private readonly struct Connection
        {
            public ConnectionSide SourceSide { get; init; }
            public ConnectionSide TargetSide { get; init; }
            
        }
    }
}