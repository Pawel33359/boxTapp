namespace Packing;

public sealed record PackingPlacement(
    string ItemId,
    Position PositionStart,
    Dimensions Size
        
);