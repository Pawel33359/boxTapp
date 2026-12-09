using Packing;

var box = new Dimensions(W: 15, H: 5, D: 15);

var items = new List<PackingItem>
{
    new("item-1", new Dimensions(W: 5, H: 5, D: 4)),
    new("item-2", new Dimensions(W: 5, H: 5, D: 4)),
    new("item-3", new Dimensions(W: 5, H: 5, D: 4)),
    new("item-4", new Dimensions(W: 2, H: 2, D: 2)),
    new("item-5", new Dimensions(W: 2, H: 2, D: 2)),
    new("item-6", new Dimensions(W: 2, H: 2, D: 2)),
    new("item-7", new Dimensions(W: 2, H: 2, D: 2)),
    new("item-8", new Dimensions(W: 2, H: 2, D: 2)),
    new("item-9", new Dimensions(W: 2, H: 2, D: 2)),
    new("item-10", new Dimensions(W: 2, H: 2, D: 2)),
    new("item-11", new Dimensions(W: 2, H: 2, D: 2)),
    new("item-12", new Dimensions(W: 2, H: 2, D: 2)),
    new("item-13", new Dimensions(W: 3, H: 2, D: 5)),
    new("item-14", new Dimensions(W: 3, H: 2, D: 5)),
    new("item-15", new Dimensions(W: 3, H: 2, D: 5)),
    new("item-16", new Dimensions(W: 3, H: 2, D: 5)),
    new("item-17", new Dimensions(W: 4, H: 7, D: 2)),
    new("item-18", new Dimensions(W: 8, H: 2, D: 4)),
    new("item-19", new Dimensions(W: 8, H: 6, D: 4)),
    new("item-20", new Dimensions(W: 8, H: 6, D: 4)),
};

var algorithm = new BoxAlgorithm(box, items);

// bool canFit = algorithm.InitialCheckAll();

// Console.WriteLine($"Can Items Fit in Box: {canFit}");
// Console.WriteLine("================================");

// algorithm.LogBoxAndItems();


// var availableCorners = algorithm.GetCorners();

// Console.WriteLine(availableCorners.Count);

// foreach(var corner in availableCorners)
// {
//     Console.WriteLine("================================");
//     Console.WriteLine($"x: {corner.X}");
//     Console.WriteLine($"y: {corner.Y}");
//     Console.WriteLine($"z: {corner.Z}");
//     Console.WriteLine("================================");
    
// }
algorithm.RunPack();