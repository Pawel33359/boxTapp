using Packing;

var box = new Dimensions(X: 150, Y: 50, Z: 100);

var items = new List<PackingItem>
{
    new("item-1", new Dimensions(X: 20, Y: 20, Z: 40)),
    new("item-2", new Dimensions(X: 10, Y: 15, Z: 20)),
    new("item-3", new Dimensions(X: 50, Y: 25, Z: 30)),
    new("item-4", new Dimensions(X: 10, Y: 10, Z: 10))
};

var algorithm = new BoxAlgorithm(box, items);

bool canFit = algorithm.IndividualFitCheck();

Console.WriteLine($"Can Items Fit in Box: {canFit}");
Console.WriteLine("================================");

algorithm.LogBoxAndItems();