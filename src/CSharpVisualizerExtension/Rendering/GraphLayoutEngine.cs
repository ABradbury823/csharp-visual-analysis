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
        private const int MaxColumnsPreferred = 4;
        private const int MaxComponentWidth = 3;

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

            var components = FindHierarchyComponents(typeNames, hierarchyChildren, hierarchyParents);

            components = OrderComponentsByDependencies(components, dependencyNeighbors);

            return PackComponents(components, hierarchyChildren, hierarchyParents, dependencyNeighbors);
        }

        /// <summary>
        /// Finds connected components using ONLY hierarchy edges (inheritance/implementation).
        /// Each disconnected hierarchy tree becomes its own component.
        /// </summary>
        private static List<List<string>> FindHierarchyComponents(
            HashSet<string> typeNames,
            Dictionary<string, List<string>> hierarchyChildren,
            Dictionary<string, List<string>> hierarchyParents)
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

                    // Only traverse hierarchy edges (NOT dependencies)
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
                }

                components.Add(component);
            }

            return components;
        }

        /// <summary>
        /// Orders components to place highly connected components near each other.
        /// Uses a greedy approach: start with the largest component, then repeatedly
        /// pick the component with the most dependencies to already-placed components.
        /// </summary>
        private static List<List<string>> OrderComponentsByDependencies(
            List<List<string>> components,
            Dictionary<string, HashSet<string>> dependencyNeighbors)
        {
            if (components.Count <= 1)
            {
                return components;
            }

            var ordered = new List<List<string>>();
            var remaining = new HashSet<List<string>>(components);

            // Start with the largest component (most types)
            var first = components.OrderByDescending(c => c.Count).First();
            ordered.Add(first);
            remaining.Remove(first);

            // Add components with most connections to already-placed components
            while (remaining.Count > 0)
            {
                var placedTypes = new HashSet<string>(ordered.SelectMany(c => c));

                var next = remaining
                    .Select(comp => new
                    {
                        Component = comp,
                        ConnectionScore = comp.Sum(type =>
                            dependencyNeighbors[type].Count(dep => placedTypes.Contains(dep)))
                    })
                    .OrderByDescending(x => x.ConnectionScore)
                    .ThenByDescending(x => x.Component.Count)
                    .First()
                    .Component;

                ordered.Add(next);
                remaining.Remove(next);
            }

            return ordered;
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

                // Adjust vertical positions to minimize dependency distances
                orderedLayers = AdjustVerticalPositions(orderedLayers, hierarchyChildren, hierarchyParents, dependencyNeighbors, componentSet);

                var width = orderedLayers.Count > 0 ? orderedLayers.Max(layer => layer.Count) : 0;
                var height = orderedLayers.Count;

                // Clamp width to prevent extremely wide single components
                if (width > MaxComponentWidth)
                {
                    orderedLayers = WrapWideComponent(orderedLayers, MaxComponentWidth);
                    width = MaxComponentWidth;
                    height = orderedLayers.Count;
                }

                componentLayouts.Add(new ComponentLayout
                {
                    Layers = orderedLayers,
                    Width = width,
                    Height = height
                });
            }

            return PackComponentsIntoGrid(componentLayouts, MaxColumnsPreferred);
        }

        /// <summary>
        /// Wraps a wide component by redistributing nodes across additional rows.
        /// Maintains layer ordering (top layers stay above bottom layers).
        /// </summary>
        private static List<List<string>> WrapWideComponent(List<List<string>> layers, int maxWidth)
        {
            var newLayers = new List<List<string>>();

            foreach (var layer in layers)
            {
                if (layer.Count <= maxWidth)
                {
                    newLayers.Add(layer);
                }
                else
                {
                    // Split wide layer into multiple rows
                    for (int i = 0; i < layer.Count; i += maxWidth)
                    {
                        var chunk = layer.Skip(i).Take(maxWidth).ToList();
                        newLayers.Add(chunk);
                    }
                }
            }

            return newLayers;
        }

        /// <summary>
        /// Adjusts vertical positions of nodes with dependency edges to be closer to their dependencies
        /// when there is available vertical space.
        /// </summary>
        private static List<List<string>> AdjustVerticalPositions(
            List<List<string>> layers,
            Dictionary<string, List<string>> hierarchyChildren,
            Dictionary<string, List<string>> hierarchyParents,
            Dictionary<string, HashSet<string>> dependencyNeighbors,
            HashSet<string> componentNodes)
        {
            if (layers.Count <= 1)
            {
                return layers;
            }

            // Build a map of node -> current layer
            var nodeLayer = new Dictionary<string, int>();
            for (int i = 0; i < layers.Count; i++)
            {
                foreach (string node in layers[i])
                {
                    nodeLayer[node] = i;
                }
            }

            // Calculate hierarchy constraints for each node (min/max layer)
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
            int iterations = 0;
            const int MaxIterations = 3;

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

                    // Clamp ideal layer within hierarchy constraints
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
                // If the current component doesn't fit in the remaining columns, move to the next row
                if (currentColOffset > 0 && currentColOffset + layout.Width > maxColumns)
                {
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

            // BFS to assign depth based on hierarchy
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
        /// Orders nodes within each layer using barycenter heuristic (center of mass)
        /// to reduce edge crossings.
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

            // Perform refinement sweeps with center of mass calculation
            for (var iteration = 0; iteration < 2; iteration++)
            {
                // Down sweep (look up to parents)
                for (var i = 1; i < layers.Count; i++)
                {
                    layers[i] = SortLayerByBarycenter(layers[i], position, hierarchyChildren, dependencyNeighbors, isParentLookup: true);
                    UpdatePositions(layers[i], position);
                }

                // Up sweep (look down to children)
                for (var i = layers.Count - 2; i >= 0; i--)
                {
                    layers[i] = SortLayerByBarycenter(layers[i], position, hierarchyChildren, dependencyNeighbors, isParentLookup: false);
                    UpdatePositions(layers[i], position);
                }
            }

            return layers;
        }

        /// <summary>
        /// Sorts a single layer of nodes based on the average position of their connected neighbors
        /// </summary>
        /// <param name="layer">The layer of nodes to sort.</param>
        /// <param name="position">A dictionary mapping node names to their current positions.</param>
        /// <param name="hierarchyChildren">A dictionary mapping parent nodes to their child nodes.</param>
        /// <param name="dependencyNeighbors">A dictionary mapping nodes to their dependency neighbors.</param>
        /// <param name="isParentLookup">Indicates whether to look up parents or children for barycenter calculation.</param>
        /// <returns>The sorted list of nodes for the layer.</returns>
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
                    // Look up parents (nodes in the layer above)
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
                    // Look up children (nodes in the layer below)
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
