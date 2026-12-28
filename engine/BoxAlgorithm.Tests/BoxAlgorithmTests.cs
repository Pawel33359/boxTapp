using Packing;

namespace BoxAlgorithm.Tests;

public class BoxAlgorithmTests
{
    [Fact]
    public void RunPack_PacksFiveItemsInOneBox()
    {
        var box = new Dimensions(5, 2, 2);
        var items = new List<PackingItem>
        {
            new("item-1", new Dimensions(1, 2, 2)),
            new("item-2", new Dimensions(1, 2, 2)),
            new("item-3", new Dimensions(1, 2, 2)),
            new("item-4", new Dimensions(1, 2, 2)),
            new("item-5", new Dimensions(1, 2, 2))
        };

        var algorithm = new Packing.BoxAlgorithm(box, items);

        Assert.True(algorithm.RunPack());
    }

    [Fact]
    public void GetPackingPath_ReturnsEachPlacementAndCornerTransitionInOrder()
    {
        var algorithm = new Packing.BoxAlgorithm(
            new Dimensions(2, 1, 1),
            new List<PackingItem>
            {
                new("item-1", new Dimensions(1, 1, 1)),
                new("item-2", new Dimensions(1, 1, 1))
            });

        Assert.True(algorithm.RunPack());

        var path = algorithm.GetPackingPath();

        Assert.Equal(2, path.Count);
        Assert.Equal("item-1", path[0].PackedItem.ItemId);
        Assert.Equal(new Position(0, 0, 0), path[0].RemovedCorner);
        Assert.Equal(3, path[0].AddedCorners.Count);
        Assert.Equal("item-2", path[1].PackedItem.ItemId);
        Assert.Equal(new Position(1, 0, 0), path[1].PackedItem.PositionStart);
        Assert.Equal(3, path[1].AddedCorners.Count);
    }

    [Fact]
    public void RunPack_ReturnsFalseWhenTotalItemVolumeExceedsBox()
    {
        var box = new Dimensions(3, 2, 2);
        var items = new List<PackingItem>
        {
            new("item-1", new Dimensions(2, 2, 2)),
            new("item-2", new Dimensions(2, 2, 2)),
            new("item-3", new Dimensions(2, 2, 2)),
            new("item-4", new Dimensions(2, 2, 2)),
            new("item-5", new Dimensions(2, 2, 2))
        };

        var algorithm = new Packing.BoxAlgorithm(box, items);

        Assert.False(algorithm.RunPack());
    }

    [Fact]
    public void RunPack_ReturnsFalseWhenAtLeastOneItemIsLargerInEveryOrientation()
    {
        var box = new Dimensions(4, 4, 4);
        var items = new List<PackingItem>
        {
            new("item-1", new Dimensions(2, 2, 2)),
            new("item-2", new Dimensions(2, 2, 2)),
            new("item-3", new Dimensions(2, 2, 2)),
            new("item-4", new Dimensions(2, 2, 2)),
            new("item-5", new Dimensions(5, 1, 1))
        };

        var algorithm = new Packing.BoxAlgorithm(box, items);

        Assert.False(algorithm.RunPack());
    }
}
