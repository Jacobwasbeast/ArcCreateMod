using System;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Core;

namespace ArcCreate.Equipment.Blueprints;

internal readonly struct BlueprintPlacement
{
    private const int DirectionBits = 3;
    private const int DirectionMask = 7;
    private const float RightAngle = 90.0f;
    private const float HalfTurn = 180.0f;

    internal BlueprintPlacement(Direction facing, Direction orientation, int size)
    {
        Facing = facing;
        Orientation = orientation;
        Size = size;
    }

    internal BlueprintPlacement(int packed) : this(Direction.From3DDataValue(packed & DirectionMask),
        Direction.From3DDataValue(packed >> DirectionBits & DirectionMask), packed >> DirectionBits * 2)
    {
    }

    internal static BlueprintPlacement Default { get; } = new(Direction.South, Direction.Down, 1);

    internal Direction Facing { get; }
    internal Direction Orientation { get; }
    internal int Size { get; }

    internal int Packed => Facing.Data3D | Orientation.Data3D << DirectionBits | Size << DirectionBits * 2;
    internal bool IsOnWall => Facing.Axis != DirectionAxis.Y;
    internal Direction Upwards =>
        IsOnWall ? Direction.UP : Facing == Direction.UP ? Orientation : Orientation.GetOpposite();
    internal Direction Sideways => IsOnWall ? Facing.GetCounterClockWise() : Orientation.GetClockWise();
    internal float Pitch => IsOnWall ? 0.0f : -RightAngle * Facing.StepY;

    internal float Yaw
    {
        get
        {
            if (IsOnWall)
                return Facing.Data2D * RightAngle;
            return Orientation.Axis != DirectionAxis.Y ? HalfTurn + Orientation.ToYRot() : 0.0f;
        }
    }

    internal int FindSection(Vector3d hit)
    {
        if (Size == 1)
            return 0;
        Vector3d flat = hit.Rotate(Yaw, DirectionAxis.Y).Rotate(-Pitch, DirectionAxis.X);
        double shift = Size == 3 ? 1.5 : 0.5;
        int x = Math.Clamp((int)Math.Floor(flat.X + shift), 0, Size - 1);
        int y = Math.Clamp((int)Math.Floor(flat.Y + shift), 0, Size - 1);
        return x + y * Size;
    }
}
