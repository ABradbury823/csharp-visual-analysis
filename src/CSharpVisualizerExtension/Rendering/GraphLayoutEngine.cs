using Analyzer.Models;
using System.Collections.Generic;
using System.Linq;

namespace CSharpVisualizerExtension.Rendering
{
    /// <summary>
    /// Assigns grid positions to types using a layered graph layout approach.
    /// Hierarchy edges (inheritance/implementation) flow top-down;
    /// dependency edges keep related nodes close horizontally.
    /// </summary>
    public static class GraphLayoutEngine
    {
        /// <summary>
        /// Computes (row, column) positions for every type based on relationships.
        /// </summary>
        public static Dictionary<string, GridPosition> ComputeLayout(
            IEnumerable<TypeData> allTypes,
            IReadOnlyList<RelationshipData> relationships)
        {
            var typeNames = new HashSet<string>(allTypes.Select(t => t.FullyQualifiedName));

            // Build adjacency: parent → children (hierarchy edges)
            var hierarchyChildren = new Dictionary<string, List<string>>();
            var hierarchyParents = new Dictionary<string, List<string>>();

            // Build adjacency: dependency/association edges (bidirectional for proximity)
            var dependencyNeighbors = new Dictionary<string, List<string>>();

            foreach (string name in typeNames)
            {
                hierarchyChildren[name] = [];
                hierarchyParents[name] = [];
                dependencyNeighbors[name] = [];
            }

            foreach (RelationshipData rel in relationships)
            {
                if (!typeNames.Contains(rel.Source) || !typeNames.Contains(rel.Target))
                {
                    continue;
                }

                if (rel.Type == RelationshipType.Inheritance || rel.Type == RelationshipType.Implementation)
                {
                    // Target is the base/interface, Source is the derived/implementor
                    hierarchyChildren[rel.Target].Add(rel.Source);
                    hierarchyParents[rel.Source].Add(rel.Target);
                }
                else
                {
                    dependencyNeighbors[rel.Source].Add(rel.Target);
                    dependencyNeighbors[rel.Target].Add(rel.Source);
                }
            }

            // --- Layer Assignment via longest-path from roots ---
            var layers = AssignLayers(typeNames, hierarchyChildren, hierarchyParents);

            // --- Order nodes within each layer to reduce crossings ---
            var orderedLayers = OrderWithinLayers(layers, hierarchyChildren, dependencyNeighbors);

            // --- Build final positions ---
            var positions = new Dictionary<string, GridPosition>();
            for (int row = 0; row < orderedLayers.Count; row++)
            {
                for (int col = 0; col < orderedLayers[row].Count; col++)
                {
                    positions[orderedLayers[row][col]] = new GridPosition { Row = row, Column = col };
                }
            }

            return positions;
        }

        /// <summary>
        /// Assigns each type to a layer (row). Roots (no parents) go to layer 0.
        /// Each child is placed at max(parent layers) + 1.
        /// </summary>
        private static List<List<string>> AssignLayers(
            HashSet<string> typeNames,
            Dictionary<string, List<string>> hierarchyChildren,
            Dictionary<string, List<string>> hierarchyParents)
        {
            var depth = new Dictionary<string, int>();

            // BFS from roots
            var roots = typeNames.Where(t => hierarchyParents[t].Count == 0).ToList();

            // Assign depth 0 to roots, then propagate
            var queue = new Queue<string>(roots);
            foreach (string root in roots)
            {
                depth[root] = 0;
            }

            while (queue.Count > 0)
            {
                string current = queue.Dequeue();
                foreach (string child in hierarchyChildren[current])
                {
                    int newDepth = depth[current] + 1;
                    if (!depth.ContainsKey(child) || newDepth > depth[child])
                    {
                        depth[child] = newDepth;
                        queue.Enqueue(child);
                    }
                }
            }

            // Any disconnected nodes not yet assigned get depth 0
            foreach (string name in typeNames)
            {
                if (!depth.ContainsKey(name))
                {
                    depth[name] = 0;
                }
            }

            // Group by layer
            int maxDepth = depth.Values.DefaultIfEmpty(0).Max();
            var layers = new List<List<string>>();
            for (int i = 0; i <= maxDepth; i++)
            {
                layers.Add(depth.Where(kv => kv.Value == i).Select(kv => kv.Key).ToList());
            }

            return layers;
        }

        /// <summary>
        /// Orders nodes within each layer using barycenter heuristic to reduce edge crossings.
        /// Nodes are sorted by the average column position of their connected nodes in adjacent layers.
        /// </summary>
        private static List<List<string>> OrderWithinLayers(
            List<List<string>> layers,
            Dictionary<string, List<string>> hierarchyChildren,
            Dictionary<string, List<string>> dependencyNeighbors)
        {
            // Build position lookup
            var position = new Dictionary<string, int>();
            for (int i = 0; i < layers.Count; i++)
            {
                for (int j = 0; j < layers[i].Count; j++)
                {
                    position[layers[i][j]] = j;
                }
            }

            // Sweep down then up a few times (2 iterations is usually sufficient)
            for (int iteration = 0; iteration < 2; iteration++)
            {
                // Down sweep: order layer[i] based on parents in layer[i-1]
                for (int i = 1; i < layers.Count; i++)
                {
                    layers[i] = SortLayerByBarycenter(layers[i], position, hierarchyChildren, dependencyNeighbors, isParentLookup: true);
                    UpdatePositions(layers[i], position);
                }

                // Up sweep: order layer[i] based on children in layer[i+1]
                for (int i = layers.Count - 2; i >= 0; i--)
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
            Dictionary<string, List<string>> dependencyNeighbors,
            bool isParentLookup)
        {
            var barycenters = new Dictionary<string, double>();

            foreach (string node in layer)
            {
                // Collect connected nodes in adjacent layers
                var connected = new List<string>();

                if (isParentLookup)
                {
                    // Look at nodes that have this node as a child (i.e., parents)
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
                        .DefaultIfEmpty(0)
                        .Average();
                }
                else
                {
                    // Keep original position for disconnected nodes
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

        public readonly struct GridPosition
        {
            public int Row { get; init; }
            public int Column { get; init; }
        }
    }
}
