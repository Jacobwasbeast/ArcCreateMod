using System.Collections.Generic;
using ArcCreate.Contraptions.Movement;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Chassis;

internal sealed class ChassisMovement : BlockMovement
{
    public override bool IsAllowed(Level level, BlockPos pos, BlockState state) => true;

    public override bool IsSticky(BlockState state, Direction side) => ChassisBlock.IsSticky(state, side);

    public override void AddLinked(StructureSearch search, BlockPos pos, BlockState state)
    {
        if (search.Level.GetBlockEntity(pos) is not ChassisBlockEntity chassis)
            return;
        var linked = new List<BlockPos>();
        chassis.AddBeside(state, linked);
        chassis.AddHeld(state, search.Pushed, linked);
        foreach (BlockPos next in linked)
            search.Add(next);
    }

    public override BlockState Turn(BlockState state, StructureTransform transform)
    {
        return ((ChassisBlock)state.GetBlock()).Move(state, transform.Turn);
    }
}
