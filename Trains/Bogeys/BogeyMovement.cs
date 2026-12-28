using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Movement;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Trains.Bogeys;

internal sealed class BogeyMovement : BlockMovement
{
    public override void AddLinked(StructureSearch search, BlockPos pos, BlockState state)
    {
        Direction side = AxisMath.Positive(BogeyBlock.AxisOf(state));
        search.Add(pos.Relative(side));
        search.Add(pos.Relative(side.GetOpposite()));
    }
}
