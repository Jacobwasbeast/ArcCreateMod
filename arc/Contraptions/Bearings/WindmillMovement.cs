using ArcCreate.Contraptions.Movement;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Contraptions.Bearings;

internal sealed class WindmillMovement : BlockMovement
{
    public override void AddLinked(StructureSearch search, BlockPos pos, BlockState state)
    {
        (search.Level.GetBlockEntity(pos) as WindmillBearingBlockEntity)?.DisassembleForMovement();
        search.Add(pos.Relative(FacingKineticBlock.FacingOf(state)));
    }
}
