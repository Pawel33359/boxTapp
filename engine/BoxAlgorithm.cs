namespace Packing;


public class BoxAlgorithm
{
    private readonly Dimensions _box;
    private readonly List<PackingItemOrientations> _itemsWithOrientations;

    public BoxAlgorithm(Dimensions box, List<PackingItem> items)
    {
        _box = box;
        _itemsWithOrientations = SortItems(items)
            .Select(item => new PackingItemOrientations(
                item,
                GetItemOrientations(item.Size)))
            .ToList();
    }

    private List<PackingItem> SortItems(List<PackingItem> items)
    {
        return items
            .OrderByDescending(item => item.Size.X * item.Size.Y * item.Size.Z)
            .ToList();
    }

    private List<Dimensions> GetItemOrientations(Dimensions item)
    {
        return new[]
        {
            (item.X, item.Y, item.Z), (item.Y, item.X, item.Z),
            (item.Z, item.Y, item.X), (item.X, item.Z, item.Y),
            (item.Y, item.Z, item.X), (item.Z, item.X, item.Y)
        }
        .Distinct()
        .Select(o => new Dimensions(o.Item1, o.Item2, o.Item3))
        .ToList();
    }
    
    // Checks if all items can fit in the box. Need to check different orientations
    public bool IndividualFitCheck()
    {
        foreach (var item in _itemsWithOrientations)
        {
            if (!item.Orientations.Any(orientation =>
                orientation.X <= _box.X &&
                orientation.Y <= _box.Y &&
                orientation.Z <= _box.Z))
            {
                return false;
            }
        }

        return true;
    }




    //TEST
    public double CalculateBoxVolume()
    {
        return _box.X * _box.Y * _box.Z;
    }

    public double CalculateItemsVolume()
    {
        double totalVolume = 0;
        foreach (var item in _itemsWithOrientations)
        {
            totalVolume += item.Item.Size.X * item.Item.Size.Y * item.Item.Size.Z;
        }
        return totalVolume;
    }

    public void LogBoxAndItems()
    {
        Console.WriteLine($"Box Dimensions: X={_box.X}, Y={_box.Y}, Z={_box.Z}");
        Console.WriteLine("================================");
        Console.WriteLine("Items Dimensions:");
        foreach (var item in _itemsWithOrientations)
        {
            Console.WriteLine(
                $"Item {item.Item.Id}: X={item.Item.Size.X}, Y={item.Item.Size.Y}, Z={item.Item.Size.Z}");
        }

        Console.WriteLine("================================");
        Console.WriteLine("Items Orientations:");
        Console.WriteLine("--------------------------------");
        for (var i = 0; i < _itemsWithOrientations.Count; i++)
        {
            var item = _itemsWithOrientations[i];
            Console.WriteLine($"Item {item.Item.Id} Orientations:");
            foreach (var orientation in item.Orientations)
            {
                Console.WriteLine($"X={orientation.X}, Y={orientation.Y}, Z={orientation.Z}");
            }

            if (i < _itemsWithOrientations.Count - 1)
                Console.WriteLine("....................................");
        }
    }
}