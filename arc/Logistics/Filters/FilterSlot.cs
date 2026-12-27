using ConsolesForever.Core;

namespace ArcCreate.Logistics.Filters;

internal readonly struct FilterSlot
{
    private const float Pixels = 16.0f;
    private const float QuarterTurn = 90.0f;
    private const float DefaultReach = 0.25f;

    internal FilterSlot(Direction side, float height, float depth, float pitch, bool isFlipped = false)
    {
        float reach = (depth - Pixels / 2.0f) / Pixels;
        X = 0.5f + side.StepX * reach;
        Y = height / Pixels;
        Z = 0.5f + side.StepZ * reach;
        Yaw = -QuarterTurn * side.Data2D + (isFlipped ? 0.0f : 2.0f * QuarterTurn);
        Pitch = pitch;
    }

    private FilterSlot(float x, float y, float z, float yaw, float pitch)
    {
        X = x;
        Y = y;
        Z = z;
        Yaw = yaw;
        Pitch = pitch;
    }

    internal float X { get; }
    internal float Y { get; }
    internal float Z { get; }
    internal float Yaw { get; }
    internal float Pitch { get; }
    internal float Reach { get; init; } = DefaultReach;
    internal float AimDrop { get; init; }

    internal static FilterSlot At((float X, float Y, float Z) place, float yaw, float pitch)
    {
        return new FilterSlot(place.X, place.Y, place.Z, yaw, pitch);
    }

    internal static FilterSlot Centred(Direction side, float depth, Direction bottom)
    {
        if (side.Axis != DirectionAxis.Y)
            return new FilterSlot(side, Pixels / 2.0f, depth, 0.0f);
        return new FilterSlot(bottom, side == Direction.UP ? depth : Pixels - depth, Pixels / 2.0f,
            side == Direction.UP ? QuarterTurn : -QuarterTurn);
    }

    internal FilterSlot Moved(Direction towards, float pixels)
    {
        float distance = pixels / Pixels;
        return new FilterSlot(X + towards.StepX * distance, Y + towards.StepY * distance,
            Z + towards.StepZ * distance, Yaw, Pitch);
    }

    internal bool Contains(float x, float y, float z) => DistanceSqrTo(x, y, z) < Reach * Reach;

    internal float DistanceSqrTo(float x, float y, float z)
    {
        float dx = x - X;
        float dy = y - Y + AimDrop / Pixels;
        float dz = z - Z;
        return dx * dx + dy * dy + dz * dz;
    }
}
