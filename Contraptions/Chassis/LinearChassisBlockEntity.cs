using System.Collections.Generic;
using ArcCreate.Contraptions.Movement;
using ArcCreate.Settings;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Contraptions.Chassis;

public sealed class LinearChassisBlockEntity : ChassisBlockEntity
{
    private static readonly NumberRange s_range =
        new("create.contraptions.chassis.range", CreateChassis.BlocksUnit, ContraptionSettings.ChassisReach)
        {
            CopyKey = CopyKeys.Reach
        };

    public LinearChassisBlockEntity() : base(s_range)
    {
    }

    public override ulong GetType() => CreateChassis.LinearType.GetGameType();

    protected override ChassisBlockEntity Create() => new LinearChassisBlockEntity();

    internal override void AddBeside(BlockState state, List<BlockPos> found)
    {
        foreach (Direction side in Direction.Values)
        {
            BlockPos next = Pos.Relative(side);
            if (!Level.HasChunkAt(next) || LinearChassisBlock.IsSameRow(state, Level.GetBlockState(next)))
                found.Add(next);
        }
    }

    internal override void AddHeld(BlockState state, Direction pushed, List<BlockPos> held)
    {
        foreach (Direction side in Direction.Values)
            if (side.Axis == ChassisBlock.AxisOf(state) && (side == pushed || ChassisBlock.IsSticky(state, side)))
                AddLine(side, held);
    }

    private void AddLine(Direction side, List<BlockPos> held)
    {
        for (int i = 1; i <= Reach; i++)
        {
            BlockPos pos = Pos.Relative(side, i);
            BlockState state = Level.GetBlockState(pos);
            if (!CanHold(pos, state))
                return;
            held.Add(pos);
            if (BlockMovement.Of(state).IsNotSupportive(state, side))
                return;
        }
    }
}
