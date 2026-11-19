namespace Packing;

public sealed record PackingItemOrientations(
    PackingItem Item,
    List<Dimensions> Orientations);