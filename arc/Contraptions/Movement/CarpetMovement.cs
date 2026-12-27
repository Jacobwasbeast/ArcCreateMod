using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Movement;

internal sealed class CarpetMovement : BlockMovement
{
    public override bool IsBrittle(BlockState state) => true;

    public override bool IsAttachedTowards(Level level, BlockPos pos, BlockState state, Direction side)
    {
        return side == Direction.Down;
    }

    public override bool IsNotSupportive(BlockState state, Direction side) => side == Direction.UP;
}
