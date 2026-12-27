using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Movement;

internal sealed class DoorMovement : BlockMovement
{
    public override bool IsAttachedTowards(Level level, BlockPos pos, BlockState state, Direction side)
    {
        return side == Direction.Down || side == Direction.UP && state.GetValue(DoorBlock.Half) == DoorBlock.Lower;
    }
}
