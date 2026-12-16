using BstRegistryApp.Models;

namespace BstRegistryApp.Tests;

public sealed class BinarySearchTreeTests
{
    private static BinarySearchTree CreateDemoTree()
    {
        var tree = new BinarySearchTree();
        foreach (int val in new[] { 50, 30, 70, 20, 40, 60, 80 })
        {
            tree.Add(val);
        }

        return tree;
    }

    [Fact]
    public void AddAndTraversals_DemoSet_ReturnsExpectedSequencesAndMetrics()
    {
        BinarySearchTree tree = CreateDemoTree();

        Assert.Equal(7, tree.Count);
        Assert.Equal(3, tree.Height());
        Assert.True(tree.TryGetMin(out int min));
        Assert.True(tree.TryGetMax(out int max));
        Assert.Equal(20, min);
        Assert.Equal(80, max);

        Assert.Equal(new[] { 50, 30, 20, 40, 70, 60, 80 }, tree.Preorder());
        Assert.Equal(new[] { 20, 30, 40, 50, 60, 70, 80 }, tree.Inorder());
        Assert.Equal(new[] { 20, 40, 30, 60, 80, 70, 50 }, tree.Postorder());
    }

    [Fact]
    public void Add_DuplicateOrOutOfRange_RejectsProperly()
    {
        var tree = new BinarySearchTree();

        Assert.True(tree.Add(100));
        Assert.False(tree.Add(100));
        Assert.Equal(1, tree.Count);

        Assert.Throws<ArgumentOutOfRangeException>(() => tree.Add(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => tree.Add(1_000_000));
    }

    [Fact]
    public void Contains_RecordsExactSearchPath()
    {
        BinarySearchTree tree = CreateDemoTree();

        bool found = tree.Contains(40, out IReadOnlyList<int> foundPath);
        bool notFound = tree.Contains(65, out IReadOnlyList<int> missedPath);

        Assert.True(found);
        Assert.Equal(new[] { 50, 30, 40 }, foundPath);

        Assert.False(notFound);
        Assert.Equal(new[] { 50, 70, 60 }, missedPath);
    }

    [Fact]
    public void Delete_LeafOneChildAndTwoChildrenIncludingRoot_MaintainsBstOrder()
    {
        BinarySearchTree tree = CreateDemoTree();

        Assert.True(tree.Delete(20));
        Assert.Equal(new[] { 30, 40, 50, 60, 70, 80 }, tree.Inorder());

        Assert.True(tree.Delete(30));
        Assert.Equal(new[] { 40, 50, 60, 70, 80 }, tree.Inorder());

        Assert.True(tree.Delete(50));
        Assert.Equal(new[] { 40, 60, 70, 80 }, tree.Inorder());
        Assert.Equal(60, tree.Root!.Value);
        Assert.Equal(4, tree.Count);
        Assert.False(tree.Delete(999));
    }

    [Fact]
    public void Delete_RootAsLeafAndRootWithOneChild_HandlesEdgeCases()
    {
        var single = new BinarySearchTree();
        single.Add(42);
        Assert.True(single.Delete(42));
        Assert.Null(single.Root);
        Assert.Equal(0, single.Count);
        Assert.False(single.TryGetMin(out _));

        var oneChildRoot = new BinarySearchTree();
        oneChildRoot.Add(10);
        oneChildRoot.Add(5);
        Assert.True(oneChildRoot.Delete(10));
        Assert.NotNull(oneChildRoot.Root);
        Assert.Equal(5, oneChildRoot.Root.Value);
        Assert.Equal(1, oneChildRoot.Count);
    }
}
