using ArcCreate.Contraptions.Bearings;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Contraptions.Stabilizing;

internal sealed class StabilizingMovement : BearingMovement
{
    public override void AddLinked(StructureSearch search, BlockPos pos, BlockState state)
    {
        if (!search.Stabilizes(pos, FacingKineticBlock.FacingOf(state)))
            base.AddLinked(search, pos, state);
    }
}
