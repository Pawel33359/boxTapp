namespace Packing;

public sealed record PackingPathStep(
    List<Position> AddedCorners,
    Position RemovedCorner,
    PackingPlacement PackedItem);