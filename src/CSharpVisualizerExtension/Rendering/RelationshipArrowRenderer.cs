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

                var (sourceSide, targetSide) = DetermineConnectionSides(sourceBox, targetBox);

                var start = sourceBox.GetConnectionPoint(sourceSide);
                var end = targetBox.GetConnectionPoint(targetSide);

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
        private static (ConnectionSide sourceSide, ConnectionSide targetSide) DetermineConnectionSides(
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

            double deltaX = Math.Abs(targetCenterX - sourceCenterX);
            double deltaY = Math.Abs(targetCenterY - sourceCenterY);

            // If the vertical distance is greater, connect top/bottom
            if (deltaY >= deltaX)
            {
                return sourceCenterY < targetCenterY
                    ? (ConnectionSide.Bottom, ConnectionSide.Top)    // Source above target
                    : (ConnectionSide.Top, ConnectionSide.Bottom);   // Source below target
            }

            // Otherwise connect left/right
            return sourceCenterX < targetCenterX
                ? (ConnectionSide.Right, ConnectionSide.Left)    // Source left of target
                : (ConnectionSide.Left, ConnectionSide.Right);   // Source right of target
        }
    }
}