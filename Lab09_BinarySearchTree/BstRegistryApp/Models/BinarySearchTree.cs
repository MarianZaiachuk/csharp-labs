namespace BstRegistryApp.Models;

public sealed class BinarySearchTree
{
    public const int MinAllowedId = 1;
    public const int MaxAllowedId = 999_999;

    public Node? Root { get; private set; }
    public int Count { get; private set; }

    public static bool IsValidInventoryId(int value) =>
        value >= MinAllowedId && value <= MaxAllowedId;

    public bool Add(int value)
    {
        if (!IsValidInventoryId(value))
        {
            throw new ArgumentOutOfRangeException(
                nameof(value),
                $"Інвентарний номер має бути в діапазоні від {MinAllowedId} до {MaxAllowedId}.");
        }

        if (Root == null)
        {
            Root = new Node(value);
            Count = 1;
            return true;
        }

        Node current = Root;
        while (true)
        {
            if (value == current.Value)
            {
                return false;
            }

            if (value < current.Value)
            {
                if (current.Left == null)
                {
                    current.Left = new Node(value);
                    Count++;
                    return true;
                }

                current = current.Left;
            }
            else
            {
                if (current.Right == null)
                {
                    current.Right = new Node(value);
                    Count++;
                    return true;
                }

                current = current.Right;
            }
        }
    }

    public bool Contains(int value) => Contains(value, out _);

    public bool Contains(int value, out IReadOnlyList<int> visitedPath)
    {
        var path = new List<int>();
        Node? current = Root;

        while (current != null)
        {
            path.Add(current.Value);
            if (value == current.Value)
            {
                visitedPath = path;
                return true;
            }

            current = value < current.Value ? current.Left : current.Right;
        }

        visitedPath = path;
        return false;
    }

    public bool Delete(int value)
    {
        bool deleted = false;
        Root = DeleteRecursive(Root, value, ref deleted);
        if (deleted)
        {
            Count--;
        }

        return deleted;
    }

    public int Height() => GetHeightRecursive(Root);

    public bool TryGetMin(out int min)
    {
        if (Root == null)
        {
            min = 0;
            return false;
        }

        Node current = Root;
        while (current.Left != null)
        {
            current = current.Left;
        }

        min = current.Value;
        return true;
    }

    public bool TryGetMax(out int max)
    {
        if (Root == null)
        {
            max = 0;
            return false;
        }

        Node current = Root;
        while (current.Right != null)
        {
            current = current.Right;
        }

        max = current.Value;
        return true;
    }

    public void Clear()
    {
        Root = null;
        Count = 0;
    }

    public IReadOnlyList<int> Preorder()
    {
        var result = new List<int>(Count);
        PreorderRecursive(Root, result);
        return result;
    }

    public IReadOnlyList<int> Inorder()
    {
        var result = new List<int>(Count);
        InorderRecursive(Root, result);
        return result;
    }

    public IReadOnlyList<int> Postorder()
    {
        var result = new List<int>(Count);
        PostorderRecursive(Root, result);
        return result;
    }

    private static Node? DeleteRecursive(Node? node, int value, ref bool deleted)
    {
        if (node == null)
        {
            return null;
        }

        if (value < node.Value)
        {
            node.Left = DeleteRecursive(node.Left, value, ref deleted);
            return node;
        }

        if (value > node.Value)
        {
            node.Right = DeleteRecursive(node.Right, value, ref deleted);
            return node;
        }

        deleted = true;

        if (node.Left == null && node.Right == null)
        {
            return null;
        }

        if (node.Left == null)
        {
            return node.Right;
        }

        if (node.Right == null)
        {
            return node.Left;
        }

        Node successor = FindMinNode(node.Right);
        node.Value = successor.Value;
        bool ignored = false;
        node.Right = DeleteRecursive(node.Right, successor.Value, ref ignored);
        return node;
    }

    private static Node FindMinNode(Node node)
    {
        while (node.Left != null)
        {
            node = node.Left;
        }

        return node;
    }

    private static int GetHeightRecursive(Node? node)
    {
        if (node == null)
        {
            return 0;
        }

        return 1 + Math.Max(GetHeightRecursive(node.Left), GetHeightRecursive(node.Right));
    }

    private static void PreorderRecursive(Node? node, List<int> output)
    {
        if (node == null)
        {
            return;
        }

        output.Add(node.Value);
        PreorderRecursive(node.Left, output);
        PreorderRecursive(node.Right, output);
    }

    private static void InorderRecursive(Node? node, List<int> output)
    {
        if (node == null)
        {
            return;
        }

        InorderRecursive(node.Left, output);
        output.Add(node.Value);
        InorderRecursive(node.Right, output);
    }

    private static void PostorderRecursive(Node? node, List<int> output)
    {
        if (node == null)
        {
            return;
        }

        PostorderRecursive(node.Left, output);
        PostorderRecursive(node.Right, output);
        output.Add(node.Value);
    }
}
