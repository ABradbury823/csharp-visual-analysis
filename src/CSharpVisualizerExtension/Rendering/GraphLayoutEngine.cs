using Analyzer.Models;
using System.Collections.Generic;
using System.Linq;

namespace CSharpVisualizerExtension.Rendering
{
    /// <summary>
    /// Assigns grid positions to types using a layered graph layout approach with component clustering.
    /// Hierarchy edges (inheritance/implementation) flow top-down;
    /// dependency edges keep related nodes close horizontally.
    /// </summary>
    public static class GraphLayoutEngine
    {
        private const int MaxColumnsPreferred = 6;

        /// <summary>
        /// Computes (row, column) positions for every type based on relationships.
        /// </summary>
        public static Dictionary<string, GridPosition> ComputeLayout(
            IEnumerable<TypeData> allTypes,
            IReadOnlyList<RelationshipData> relationships)
        {
            var typeNames = new HashSet<string>(allTypes.Select(t => t.FullyQualifiedName));

            // Build adjacency graphs
            var hierarchyChildren = new Dictionary<string, List<string>>();
            var hierarchyParents = new Dictionary<string, List<string>>();
            var dependencyNeighbors = new Dictionary<string, HashSet<string>>();

            foreach (var name in typeNames)
            {
                hierarchyChildren[name] = [];
                hierarchyParents[name] = [];
                dependencyNeighbors[name] = [];
            }

            foreach (var rel in relationships)
            {
                if (!typeNames.Contains(rel.Source) || !typeNames.Contains(rel.Target))
                {
                    continue;
                }

                if (rel.Type == RelationshipType.Inheritance || rel.Type == RelationshipType.Implementation)
                {
                    hierarchyChildren[rel.Target].Add(rel.Source);
                    hierarchyParents[rel.Source].Add(rel.Target);
                }
                else
                {
                    dependencyNeighbors[rel.Source].Add(rel.Target);
                    dependencyNeighbors[rel.Target].Add(rel.Source);
                }
            }

            // Partition into components based on hierarchy + strong dependencies
            var components = FindComponents(typeNames, hierarchyChildren, hierarchyParents, dependencyNeighbors);

            // Lay out each component independently, then pack them into the grid
            return PackComponents(components, hierarchyChildren, hierarchyParents, dependencyNeighbors);
        }

        /// <summary>
        /// Finds connected components considering both hierarchy and dependency edges.
        /// </summary>
        private static List<List<string>> FindComponents(
            HashSet<string> typeNames,
            Dictionary<string, List<string>> hierarchyChildren,
            Dictionary<string, List<string>> hierarchyParents,
            Dictionary<string, HashSet<string>> dependencyNeighbors)
        {
            var visited = new HashSet<string>();
            var components = new List<List<string>>();

            foreach (var typeName in typeNames)
            {
                if (visited.Contains(typeName))
                {
                    continue;
                }

                var component = new List<string>();
                var queue = new Queue<string>();
                queue.Enqueue(typeName);
                visited.Add(typeName);

                while (queue.Count > 0)
                {
                    var current = queue.Dequeue();
                    component.Add(current);

                    // Traverse hierarchy edges
                    foreach (var child in hierarchyChildren[current])
                    {
                        if (!visited.Contains(child))
                        {
                            visited.Add(child);
                            queue.Enqueue(child);
                        }
                    }

                    foreach (var parent in hierarchyParents[current])
                    {
                        if (!visited.Contains(parent))
                        {
                            visited.Add(parent);
                            queue.Enqueue(parent);
                        }
                    }

                    // Traverse strong dependency edges (bidirectional)
                    foreach (var neighbor in dependencyNeighbors[current])
                    {
                        if (!visited.Contains(neighbor))
                        {
                            visited.Add(neighbor);
                            queue.Enqueue(neighbor);
                        }
                    }
                }

                components.Add(component);
            }

            // Sort components by size descending (place larger components first)
            components.Sort((a, b) => b.Count.CompareTo(a.Count));

            return components;
        }

        /// <summary>
        /// Lays out each component and packs them into a multi-row grid.
        /// </summary>
        private static Dictionary<string, GridPosition> PackComponents(
            List<List<string>> components,
            Dictionary<string, List<string>> hierarchyChildren,
            Dictionary<string, List<string>> hierarchyParents,
            Dictionary<string, HashSet<string>> dependencyNeighbors)
        {
            var componentLayouts = new List<ComponentLayout>();

            foreach (var component in components)
            {
                var componentSet = new HashSet<string>(component);
                var layers = AssignLayers(componentSet, hierarchyChildren, hierarchyParents);
                var orderedLayers = OrderWithinLayers(layers, hierarchyChildren, dependencyNeighbors);

                orderedLayers = AdjustVerticalPositions(orderedLayers, hierarchyChildren, hierarchyParents, dependencyNeighbors, componentSet);

                var width = orderedLayers.Count > 0 ? orderedLayers.Max(layer => layer.Count) : 0;
                var height = orderedLayers.Count;

                componentLayouts.Add(new ComponentLayout
                {
                    Layers = orderedLayers,
                    Width = width,
                    Height = height
                });
            }

            // Pack components into rows with max width constraint
            return PackComponentsIntoGrid(componentLayouts, MaxColumnsPreferred);
        }

        /// <summary>
        /// Adjusts vertical positions of nodes with dependency edges to be closer to their dependencies
        /// when there is available vertical space (no hierarchy constraint violated).
        /// </summary>
        private static List<List<string>> AdjustVerticalPositions(
            List<List<string>> layers,
            Dictionary<string, List<string>> hierarchyChildren,
            Dictionary<string, List<string>> hierarchyParents,
            Dictionary<string, HashSet<string>> dependencyNeighbors,
            HashSet<string> componentNodes)
        {
            // Build a map of node -> current layer
            var nodeLayer = new Dictionary<string, int>();
            for (var i = 0; i < layers.Count; i++)
            {
                foreach (var node in layers[i])
                {
                    nodeLayer[node] = i;
                }
            }

            // Calculate constraints for each node (min/max layer based on hierarchy)
            var minLayer = new Dictionary<string, int>();
            var maxLayer = new Dictionary<string, int>();

            foreach (var node in componentNodes)
            {
                // Min layer = max(parent layers) + 1, or 0 if no parents
                var parents = hierarchyParents[node].Where(componentNodes.Contains).ToList();
                minLayer[node] = parents.Any() ? parents.Max(p => nodeLayer[p]) + 1 : 0;

                // Max layer = min(child layers) - 1, or last layer if no children
                var children = hierarchyChildren[node].Where(componentNodes.Contains).ToList();
                maxLayer[node] = children.Any() ? children.Min(c => nodeLayer[c]) - 1 : layers.Count - 1;
            }

            // For each node with dependencies, try to move it closer to dependency neighbors
            bool changed;
            var iterations = 0;
            const int MaxIterations = 5;

            do
            {
                changed = false;
                iterations++;

                foreach (var node in componentNodes)
                {
                    var neighbors = dependencyNeighbors[node].Where(componentNodes.Contains).ToList();
                    if (neighbors.Count == 0)
                    {
                        continue;
                    }

                    var currentLayer = nodeLayer[node];

                    // Calculate ideal layer (average of dependency neighbors)
                    var avgNeighborLayer = neighbors.Select(n => nodeLayer[n]).Average();
                    var idealLayer = (int)Math.Round(avgNeighborLayer);

                    // Clamp to constraints
                    var targetLayer = Math.Max(minLayer[node], Math.Min(maxLayer[node], idealLayer));

                    if (targetLayer != currentLayer)
                    {
                        // Move node to target layer
                        layers[currentLayer].Remove(node);
                        layers[targetLayer].Add(node);
                        nodeLayer[node] = targetLayer;
                        changed = true;
                    }
                }
            }
            while (changed && iterations < MaxIterations);

            // Remove empty layers
            layers = layers.Where(layer => layer.Count > 0).ToList();

            return layers;
        }

        /// <summary>
        /// Packs component layouts into a multi-row grid respecting max width.
        /// </summary>
        private static Dictionary<string, GridPosition> PackComponentsIntoGrid(
            List<ComponentLayout> componentLayouts,
            int maxColumns)
        {
            var positions = new Dictionary<string, GridPosition>();
            var currentRowOffset = 0;
            var currentColOffset = 0;
            var currentRowMaxHeight = 0;

            foreach (var layout in componentLayouts)
            {
                // Check if this component fits in the current row
                if (currentColOffset > 0 && currentColOffset + layout.Width > maxColumns)
                {
                    // Move to next row
                    currentRowOffset += currentRowMaxHeight;
                    currentColOffset = 0;
                    currentRowMaxHeight = 0;
                }

                // Place component
                for (var layerIdx = 0; layerIdx < layout.Layers.Count; layerIdx++)
                {
                    for (var nodeIdx = 0; nodeIdx < layout.Layers[layerIdx].Count; nodeIdx++)
                    {
                        var typeName = layout.Layers[layerIdx][nodeIdx];
                        var row = currentRowOffset + layerIdx;
                        var col = currentColOffset + nodeIdx;
                        positions[typeName] = new GridPosition { Row = row, Column = col };
                    }
                }

                currentColOffset += layout.Width;
                currentRowMaxHeight = Math.Max(currentRowMaxHeight, layout.Height);
            }

            return positions;
        }

        /// <summary>
        /// Assigns each type to a layer (row) within a component. Roots go to layer 0.
        /// Each child is placed at max(parent layers) + 1.
        /// </summary>
        private static List<List<string>> AssignLayers(
            HashSet<string> component,
            Dictionary<string, List<string>> hierarchyChildren,
            Dictionary<string, List<string>> hierarchyParents)
        {
            var depth = new Dictionary<string, int>();

            // Find roots within this component
            var roots = component.Where(t => hierarchyParents[t].All(p => !component.Contains(p))).ToList();

            if (roots.Count == 0)
            {
                roots = component.ToList();
            }

            var queue = new Queue<string>(roots);
            foreach (string root in roots)
            {
                depth[root] = 0;
            }

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                foreach (var child in hierarchyChildren[current])
                {
                    if (!component.Contains(child))
                    {
                        continue;
                    }

                    var newDepth = depth[current] + 1;
                    if (!depth.ContainsKey(child) || newDepth > depth[child])
                    {
                        depth[child] = newDepth;
                        queue.Enqueue(child);
                    }
                }
            }

            // Any disconnected nodes get depth 0
            foreach (var name in component)
            {
                if (!depth.ContainsKey(name))
                {
                    depth[name] = 0;
                }
            }

            // Group by layer
            var maxDepth = depth.Values.DefaultIfEmpty(0).Max();
            var layers = new List<List<string>>();
            for (var i = 0; i <= maxDepth; i++)
            {
                layers.Add(depth.Where(kv => kv.Value == i).Select(kv => kv.Key).ToList());
            }

            return layers;
        }

        /// <summary>
        /// Orders nodes within each layer using barycenter heuristic to reduce edge crossings.
        /// </summary>
        private static List<List<string>> OrderWithinLayers(
            List<List<string>> layers,
            Dictionary<string, List<string>> hierarchyChildren,
            Dictionary<string, HashSet<string>> dependencyNeighbors)
        {
            if (layers.Count == 0)
            {
                return layers;
            }

            // Build position lookup
            var position = new Dictionary<string, int>();
            for (int i = 0; i < layers.Count; i++)
            {
                for (int j = 0; j < layers[i].Count; j++)
                {
                    position[layers[i][j]] = j;
                }
            }

            // Sweep down then up (2 iterations)
            for (var iteration = 0; iteration < 2; iteration++)
            {
                // Down sweep
                for (var i = 1; i < layers.Count; i++)
                {
                    layers[i] = SortLayerByBarycenter(layers[i], position, hierarchyChildren, dependencyNeighbors, isParentLookup: true);
                    UpdatePositions(layers[i], position);
                }

                // Up sweep
                for (var i = layers.Count - 2; i >= 0; i--)
                {
                    layers[i] = SortLayerByBarycenter(layers[i], position, hierarchyChildren, dependencyNeighbors, isParentLookup: false);
                    UpdatePositions(layers[i], position);
                }
            }

            return layers;
        }

        private static List<string> SortLayerByBarycenter(
            List<string> layer,
            Dictionary<string, int> position,
            Dictionary<string, List<string>> hierarchyChildren,
            Dictionary<string, HashSet<string>> dependencyNeighbors,
            bool isParentLookup)
        {
            var barycenters = new Dictionary<string, double>();

            foreach (var node in layer)
            {
                var connected = new List<string>();

                if (isParentLookup)
                {
                    foreach (var kvp in hierarchyChildren)
                    {
                        if (kvp.Value.Contains(node))
                        {
                            connected.Add(kvp.Key);
                        }
                    }
                }
                else
                {
                    connected.AddRange(hierarchyChildren[node]);
                }

                connected.AddRange(dependencyNeighbors[node]);

                if (connected.Count > 0)
                {
                    barycenters[node] = connected
                        .Where(c => position.ContainsKey(c))
                        .Select(c => (double)position[c])
                        .DefaultIfEmpty(position.ContainsKey(node) ? position[node] : 0)
                        .Average();
                }
                else
                {
                    barycenters[node] = position.ContainsKey(node) ? position[node] : 0;
                }
            }

            return layer.OrderBy(n => barycenters[n]).ToList();
        }

        private static void UpdatePositions(List<string> layer, Dictionary<string, int> position)
        {
            for (int i = 0; i < layer.Count; i++)
            {
                position[layer[i]] = i;
            }
        }

        public struct GridPosition
        {
            public int Row { get; set; }
            public int Column { get; set; }
        }

        private struct ComponentLayout
        {
            public List<List<string>> Layers { get; set; }
            public int Width { get; set; }
            public int Height { get; set; }
        }
    }
}
