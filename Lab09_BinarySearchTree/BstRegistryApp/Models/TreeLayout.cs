namespace BstRegistryApp.Models;

public sealed record TreeNodeLayout(int Value, double X, double Y, bool IsHighlighted);

public sealed record TreeEdgeLayout(double X1, double Y1, double X2, double Y2);

public sealed record TreeDiagramLayout(
    double Width,
    double Height,
    IReadOnlyList<TreeNodeLayout> Nodes,
    IReadOnlyList<TreeEdgeLayout> Edges);

public static class TreeLayoutBuilder
{
    private const double HorizontalStep = 56.0;
    private const double VerticalStep = 64.0;
    private const double Padding = 36.0;

    public static TreeDiagramLayout Build(Node? root, IReadOnlySet<int>? highlightedValues = null)
    {
        if (root == null)
        {
            return new TreeDiagramLayout(
                420,
                220,
                Array.Empty<TreeNodeLayout>(),
                Array.Empty<TreeEdgeLayout>());
        }

        var positions = new Dictionary<Node, (double X, double Y)>();
        int orderIndex = 0;
        int maxDepth = 0;

        AssignCoordinates(root, 0, ref orderIndex, ref maxDepth, positions);

        var nodes = new List<TreeNodeLayout>(positions.Count);
        var edges = new List<TreeEdgeLayout>(positions.Count);

        foreach ((Node node, (double x, double y)) in positions)
        {
            bool highlighted = highlightedValues != null && highlightedValues.Contains(node.Value);
            nodes.Add(new TreeNodeLayout(node.Value, x, y, highlighted));

            if (node.Left != null)
            {
                var leftPos = positions[node.Left];
                edges.Add(new TreeEdgeLayout(x, y, leftPos.X, leftPos.Y));
            }

            if (node.Right != null)
            {
                var rightPos = positions[node.Right];
                edges.Add(new TreeEdgeLayout(x, y, rightPos.X, rightPos.Y));
            }
        }

        double width = Math.Max(420, orderIndex * HorizontalStep + Padding * 2);
        double height = Math.Max(220, (maxDepth + 1) * VerticalStep + Padding * 2);

        return new TreeDiagramLayout(width, height, nodes, edges);
    }

    private static void AssignCoordinates(
        Node? node,
        int depth,
        ref int orderIndex,
        ref int maxDepth,
        Dictionary<Node, (double X, double Y)> positions)
    {
        if (node == null)
        {
            return;
        }

        AssignCoordinates(node.Left, depth + 1, ref orderIndex, ref maxDepth, positions);

        double x = Padding + orderIndex * HorizontalStep;
        double y = Padding + depth * VerticalStep;
        positions[node] = (x, y);
        orderIndex++;
        if (depth > maxDepth)
        {
            maxDepth = depth;
        }

        AssignCoordinates(node.Right, depth + 1, ref orderIndex, ref maxDepth, positions);
    }
}
