using System.Collections.Generic;
using ArcCreate.Contraptions.Movement;
using ArcCreate.Kinetics;
using ArcCreate.Settings;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Contraptions.Chassis;

public sealed class RadialChassisBlockEntity : ChassisBlockEntity
{
    private static readonly NumberRange s_range =
        new("create.contraptions.chassis.radius", CreateChassis.BlocksUnit, ContraptionSettings.ChassisReach)
        {
            CopyKey = CopyKeys.Reach
        };

    public RadialChassisBlockEntity() : base(s_range)
    {
    }

    public override ulong GetType() => CreateChassis.RadialType.GetGameType();

    protected override ChassisBlockEntity Create() => new RadialChassisBlockEntity();

    internal override void AddBeside(BlockState state, List<BlockPos> found)
    {
        Direction along = AxisMath.Positive(ChassisBlock.AxisOf(state));
        AddBeside(state, Pos.Relative(along), found);
        AddBeside(state, Pos.Relative(along.GetOpposite()), found);
    }

    private void AddBeside(BlockState state, BlockPos next, List<BlockPos> found)
    {
        if (!Level.HasChunkAt(next))
        {
            found.Add(next);
            return;
        }

        BlockState other = Level.GetBlockState(next);
        if (other.GetBlock() == state.GetBlock() && ChassisBlock.AxisOf(other) == ChassisBlock.AxisOf(state))
            found.Add(next);
    }

    internal override void AddHeld(BlockState state, Direction pushed, List<BlockPos> held)
    {
        var frontier = new Queue<BlockPos>();
        var visited = new HashSet<BlockPos> { Pos };
        foreach (Direction side in Direction.Values)
            if (ChassisBlock.IsSticky(state, side))
                frontier.Enqueue(Pos.Relative(side));
        while (frontier.Count > 0)
        {
            BlockPos pos = frontier.Dequeue();
            BlockState reached = Level.GetBlockState(pos);
            if (visited.Contains(pos) || !IsInReach(pos) || !CanHold(pos, reached))
                continue;
            visited.Add(pos);
            held.Add(pos);
            BlockMovement movement = BlockMovement.Of(reached);
            foreach (Direction side in Direction.Values)
                if (side.Axis != ChassisBlock.AxisOf(state) && !movement.IsNotSupportive(reached, side))
                    frontier.Enqueue(pos.Relative(side));
        }
    }

    private bool IsInReach(BlockPos pos)
    {
        BlockPos offset = pos - Pos;
        float reach = Reach + 0.5f;
        return offset.X * offset.X + offset.Y * offset.Y + offset.Z * offset.Z < reach * reach;
    }
}
