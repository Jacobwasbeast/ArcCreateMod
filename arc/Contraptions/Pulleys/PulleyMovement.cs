using ArcCreate.Contraptions.Movement;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Pulleys;

internal sealed class PulleyMovement : BlockMovement
{
    public override bool IsAllowed(Level level, BlockPos pos, BlockState state)
    {
        return level.GetBlockEntity(pos) is not RopePulleyBlockEntity { IsRunning: true } &&
               base.IsAllowed(level, pos, state);
    }

    public override bool IsNotSupportive(BlockState state, Direction side) => side == Direction.Down;

    public override void AddLinked(StructureSearch search, BlockPos pos, BlockState state)
    {
        int length = RopeLine.Measure(search.Level, pos);
        for (int i = 1; i <= length; i++)
            search.Take(pos.Below(i));
        search.Add(pos.Below(length + 1));
    }
}
