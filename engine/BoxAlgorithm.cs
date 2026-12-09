using System.Diagnostics;

namespace Packing;


public class BoxAlgorithm
{
    private int _numberOfTries;
    private readonly Dimensions _box;
    private readonly List<PackingItemOrientations> _itemsWithOrientations;
    // private readonly List<PackingPlacement> _placements;
    private readonly List<PackingPathStep> _packingPath;

    public BoxAlgorithm(Dimensions box, List<PackingItem> items)
    {
        _box = box;
        _numberOfTries = 0;
        _itemsWithOrientations = SortItems(items).Select(item => new PackingItemOrientations(item, GetItemOrientations(item.Size)
            .Where(orientation =>
                orientation.W <= _box.W &&
                orientation.H <= _box.H &&
                orientation.D <= _box.D)
            .ToList()))
    .ToList();

        // _placements = new List<PackingPlacement>();
        _packingPath = new List<PackingPathStep>();
    }

    private List<PackingItem> SortItems(List<PackingItem> items)
    {
        return items
            .OrderByDescending(item => item.Size.W * item.Size.H * item.Size.D)
            .ToList();
    }

    private List<Dimensions> GetItemOrientations(Dimensions item)
    {
        return new[]
        {
            (item.W, item.H, item.D), (item.H, item.W, item.D),
            (item.D, item.H, item.W), (item.W, item.D, item.H),
            (item.H, item.D, item.W), (item.D, item.W, item.H)
        }
        .Distinct()
        .Select(o => new Dimensions(o.Item1, o.Item2, o.Item3))
        .ToList();
    }


    // =========================
    // INITIAL CHECKS
    
    // Checks if all items can fit in the box. Need to check different orientations
    private bool IndividualFitCheck()
    {
        foreach (var item in _itemsWithOrientations)
        {
            if (!item.Orientations.Any(orientation =>
                orientation.W <= _box.W &&
                orientation.H <= _box.H &&
                orientation.D <= _box.D))
            {
                return false;
            }
        }

        return true;
    }
    //volume check to see if the total volume of items is less than or equal to the box volume  
    private bool VolumeFitCheck()
    {
        double boxVolume = CalculateBoxVolume();
        double itemsVolume = CalculateItemsVolume();

        return itemsVolume <= boxVolume;
    }
    private double CalculateBoxVolume()
    {
        return _box.W * _box.H * _box.D;
    }

    private double CalculateItemsVolume()
    {
        return _itemsWithOrientations.Sum(item =>
            item.Item.Size.W *
            item.Item.Size.H *
            item.Item.Size.D);
    }


    // Check if all dimensions of the box and items are greater than zero
    private bool DimensionsValidateCheck()
    {
        foreach (var item in _itemsWithOrientations)
        {
            if (item.Item.Size.W <= 0 || item.Item.Size.H <= 0 || item.Item.Size.D <= 0)
            {
                return false;
            }
        }

        if (_box.W <= 0 || _box.H <= 0 || _box.D <= 0)
        {
            return false;
        }

        return true;
    }
    private bool InitialCheckAll()
    {
        bool dimensionsValid = DimensionsValidateCheck();
        if (!dimensionsValid)
        {
            Console.WriteLine("Invalid dimensions detected. All dimensions must be greater than zero.");
            return false;
        }
        bool volumeFit = VolumeFitCheck();
        if (!volumeFit)
        {
            Console.WriteLine("Total volume of items exceeds box volume. Items cannot fit.");
            return false;
        }
        bool individualFit = IndividualFitCheck();
        if (!individualFit)
        {
            Console.WriteLine("At least one item cannot fit in the box based on its dimensions.");
            return false;
        }
        return true;
        // bool initialCheck = DimensionsValidateCheck() && VolumeFitCheck() && IndividualFitCheck();
        // return initialCheck;
    }

    /*
    ============================================================
    */
    private List<Position> GetCorners()
    {
        // Return default at start
        if(_packingPath.Count == 0)
        {
            //only need bottom ones
            return new List<Position>
            {
                new(0,0,0), 
                // new(_box.W,0,0), 
                // new(_box.W,_box.H,0), 
                // new(_box.W,0,_box.D), 
                // new(_box.W,_box.H,_box.D), 
                // new(0,_box.H,0), 
                // new(0,_box.H,_box.D), 
                // new(0,0,_box.D), 
            };
        }


        // Get all removed corners from the packing path
        var removedCorners = _packingPath
            .Select(step => step.RemovedCorner)
            .ToHashSet();

        // Get all added corners from the packing path and filter out the removed corners
       return _packingPath
            .SelectMany(step => step.AddedCorners)
            .Where(corner => !removedCorners.Contains(corner))
            .ToList();
    }

    // Get all available Corners for current _placements
    private List<Position> GetNewCorners(PackingPlacement newPlacement)
    {
        List<Position> newCorners = new List<Position>
        {
            new(newPlacement.PositionStart.X + newPlacement.Size.W, newPlacement.PositionStart.Y, newPlacement.PositionStart.Z), // Next on the X axis
            new(newPlacement.PositionStart.X, newPlacement.PositionStart.Y + newPlacement.Size.H, newPlacement.PositionStart.Z), // Next on the Y axis
            new(newPlacement.PositionStart.X, newPlacement.PositionStart.Y, newPlacement.PositionStart.Z + newPlacement.Size.D), // Next on the Z axis
        };
        
        return newCorners;
    }
    private bool IsOverlapping(PackingPlacement newItemPlacement, PackingPlacement existingPlacement)
    {
        bool overlapX = newItemPlacement.PositionStart.X < existingPlacement.PositionStart.X + existingPlacement.Size.W &&
                        newItemPlacement.PositionStart.X + newItemPlacement.Size.W > existingPlacement.PositionStart.X;

        bool overlapY = newItemPlacement.PositionStart.Y < existingPlacement.PositionStart.Y + existingPlacement.Size.H &&
                        newItemPlacement.PositionStart.Y + newItemPlacement.Size.H > existingPlacement.PositionStart.Y;

        bool overlapZ = newItemPlacement.PositionStart.Z < existingPlacement.PositionStart.Z + existingPlacement.Size.D &&
                        newItemPlacement.PositionStart.Z + newItemPlacement.Size.D > existingPlacement.PositionStart.Z;

        return overlapX && overlapY && overlapZ;
    }
    private bool isOutOfBounds(PackingPlacement placement)
    {
        return placement.PositionStart.X + placement.Size.W > _box.W ||
               placement.PositionStart.Y + placement.Size.H > _box.H ||
               placement.PositionStart.Z + placement.Size.D > _box.D;
    }
    private bool TryPack(int itemIndex = 0)
    {
        if(itemIndex >= _itemsWithOrientations.Count && itemIndex == 0) return false; // No items to pack
        if(itemIndex >= _itemsWithOrientations.Count) return true; // All items have been packed successfully

        var item = _itemsWithOrientations[itemIndex];

        

        foreach (var orientation in item.Orientations)
        {
            foreach(var corner in GetCorners())
            {
                ++_numberOfTries;

                var placement = new PackingPlacement(
                    item.Item.Id,
                    corner,
                    new Dimensions(orientation.W, orientation.H, orientation.D));

                if (isOutOfBounds(placement))
                    continue;

                bool canFitInPlacement = _packingPath.All(step => !IsOverlapping(placement, step.PackedItem));
                if (!canFitInPlacement) continue;

                // Add the new placement to the packing path
                var newCorners = GetNewCorners(placement);
                _packingPath.Add(new PackingPathStep(newCorners, corner, placement));

                if (TryPack(itemIndex + 1))
                    return true; // Keep this placement: it belongs to the solution.

                // Undo this failed branch.
                _packingPath.RemoveAt(_packingPath.Count - 1);
                
            }
        }

        return false; // No candidate worked for this item.
    }

   

    public void RunPack()
    {
        bool canFit = InitialCheckAll();

        if(!canFit)
        {
            Console.WriteLine("Items cannot fit in the box based on initial checks.");
            return;
        }

        Console.WriteLine($"Initial checks passed. Starting packing process...");
        var stopwatch = Stopwatch.StartNew();


        //packing process
        bool packed = TryPack(0);


        stopwatch.Stop();

        Console.WriteLine($"Execution time: {stopwatch.ElapsedMilliseconds} ms");
        Console.WriteLine($"Total number of tries: {_numberOfTries}");
        if (!packed)
        {
            Console.WriteLine("Failed to pack all items.");
        }
        else
        {
            Console.WriteLine("Successfully packed all items.");
            Console.WriteLine("Packing Path Steps:");
            foreach (var step in _packingPath)
            {
                Console.WriteLine($"Packed Item: {step.PackedItem.ItemId} at Position: ({step.PackedItem.PositionStart.X}, {step.PackedItem.PositionStart.Y}, {step.PackedItem.PositionStart.Z}) with Size: ({step.PackedItem.Size.W}, {step.PackedItem.Size.H}, {step.PackedItem.Size.D})");
                Console.WriteLine("Added Corners:");
                foreach (var corner in step.AddedCorners)
                {
                    Console.WriteLine($"({corner.X}, {corner.Y}, {corner.Z})");
                }
                Console.WriteLine($"Removed Corner: ({step.RemovedCorner.X}, {step.RemovedCorner.Y}, {step.RemovedCorner.Z})");
                Console.WriteLine("--------------------------------");
            }
        }
    }


    //TEST
    public void LogBoxAndItems()
    {
        Console.WriteLine($"Box Dimensions: W={_box.W}, H={_box.H}, D={_box.D}");
        Console.WriteLine("================================");
        Console.WriteLine("Items Dimensions:");
        foreach (var item in _itemsWithOrientations)
        {
            Console.WriteLine(
                $"Item {item.Item.Id}: W={item.Item.Size.W}, H={item.Item.Size.H}, D={item.Item.Size.D}");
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
                Console.WriteLine($"W={orientation.W}, H={orientation.H}, D={orientation.D}");
            }

            if (i < _itemsWithOrientations.Count - 1)
                Console.WriteLine("....................................");
        }
    }
}