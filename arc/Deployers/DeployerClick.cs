using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Deployers;

internal readonly struct DeployerClick
{
    private const double Near = 1.5;
    private const double Far = 2.5;
    private const double Edge = 1.0 / 64.0;

    internal DeployerClick(Level level, Vec3 center, BlockPos pos, Direction facing)
    {
        Pos = pos;
        State = level.GetBlockState(pos);
        Origin = Move(center, facing, Near + Edge);
        HitResult hit = HasShape(State)
            ? State.Clip(level, pos, Move(center, facing, Near - Edge), Move(center, facing, Far - Edge))
            : null;
        Face = hit?.Direction ?? facing.GetOpposite();
        Location = hit?.Location ?? Move(center, facing, Far - Edge);
        Reach = hit == null ? Far - Near : Location.DistanceTo(Move(center, facing, Near));
    }

    internal BlockPos Pos { get; }
    internal BlockState State { get; }
    internal Vec3 Origin { get; }
    internal Vec3 Location { get; }
    internal Direction Face { get; }
    internal double Reach { get; }
    internal bool IsOnBlock => HasShape(State);
    internal HitResult Hit => new(Location, Face, Pos);
    internal float X => (float)(Location.X - Pos.X);
    internal float Y => (float)(Location.Y - Pos.Y);
    internal float Z => (float)(Location.Z - Pos.Z);

    private static bool HasShape(BlockState state)
    {
        return state.GetBlock() != Blocks.Air && !state.GetMaterial().IsLiquid();
    }

    private static Vec3 Move(Vec3 from, Direction facing, double distance)
    {
        return new Vec3(from.X + facing.StepX * distance, from.Y + facing.StepY * distance,
            from.Z + facing.StepZ * distance);
    }
}
