using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Redstone.Diodes;

public sealed class ToggleLatchBlock : GateBlock
{
    protected override int Delay => 1;

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        base.Tick(level, pos, state, random);
        BlockState ticked = level.GetBlockState(pos);
        if (ticked.GetBlock() == this && IsPowered(ticked) && !IsPowered(state))
            Change(level, pos, ticked.Cycle(Powering));
    }
}
