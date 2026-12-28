using ArcCreate.Contraptions.Movement;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Multiblocks;

internal sealed class MultiblockMovement : BlockMovement
{
    public override bool IsAttachedTowards(Level level, BlockPos pos, BlockState state, Direction side)
    {
        return level.GetBlockEntity(pos) is MultiblockEntity part &&
               part.PartAt(pos.Relative(side)) is { } other && other.ControllerPos.Equals(part.ControllerPos);
    }
}
