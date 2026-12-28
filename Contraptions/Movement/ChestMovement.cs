using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Contraptions.Movement;

internal sealed class ChestMovement : BlockMovement
{
    public override void AddLinked(StructureSearch search, BlockPos pos, BlockState state)
    {
        if (ChestBlock.GetConnectedDirection(state) is { } side)
            search.Add(pos.Relative(side));
    }
}
