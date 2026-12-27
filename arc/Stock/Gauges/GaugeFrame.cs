using ArcCreate.Decoration;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Stock.Gauges;

internal readonly struct GaugeFrame
{
    internal const int Count = Faces * Turns;
    private const int Faces = 3;
    private const int Turns = 4;
    private const float Middle = 0.5f;
    private const float RightAngle = 90.0f;

    private GaugeFrame(int index, Direction across, Direction outward, Direction along, float yaw, float tilt)
    {
        Index = index;
        Across = across;
        Outward = outward;
        Along = along;
        Yaw = yaw;
        Tilt = tilt;
    }

    internal int Index { get; }
    internal Direction Across { get; }
    internal Direction Outward { get; }
    internal Direction Along { get; }
    internal float Yaw { get; }
    internal float Tilt { get; }

    internal static GaugeFrame Of(BlockState state)
    {
        AttachFace face = AttachedBlock.FaceOf(state);
        return Of(face == GrindstoneBlock.Floor ? 0 : face == GrindstoneBlock.Wall ? 1 : 2,
            HorizontalBlock.FacingOf(state));
    }

    internal static GaugeFrame At(int index) => Of(index / Turns, Direction.From2DDataValue(index % Turns));

    internal (float X, float Y, float Z) Place(float x, float y, float z)
    {
        (float turnedX, float turnedY, float turnedZ) = Turn(x - Middle, y - Middle, z - Middle);
        return (turnedX + Middle, turnedY + Middle, turnedZ + Middle);
    }

    internal (float X, float Y, float Z) Turn(float x, float y, float z)
    {
        return (x * Across.StepX + y * Outward.StepX + z * Along.StepX,
            x * Across.StepY + y * Outward.StepY + z * Along.StepY,
            x * Across.StepZ + y * Outward.StepZ + z * Along.StepZ);
    }

    internal static int Measure(BlockPos offset, Direction towards)
    {
        return offset.X * towards.StepX + offset.Y * towards.StepY + offset.Z * towards.StepZ;
    }

    private static GaugeFrame Of(int face, Direction facing)
    {
        float yaw = facing.Axis == DirectionAxis.X ? -facing.ToYRot() : facing.ToYRot();
        int index = face * Turns + facing.Data2D;
        return face switch
        {
            0 => new GaugeFrame(index, facing.GetClockWise(), Direction.UP, facing.GetOpposite(), yaw, 0.0f),
            1 => new GaugeFrame(index, facing.GetClockWise(), facing, Direction.UP, yaw, RightAngle),
            _ => new GaugeFrame(index, facing.GetCounterClockWise(), Direction.Down, facing.GetOpposite(),
                yaw + 2.0f * RightAngle, 2.0f * RightAngle)
        };
    }
}
