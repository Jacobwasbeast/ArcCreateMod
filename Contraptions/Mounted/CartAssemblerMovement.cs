using ArcCreate.Contraptions.Movement;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Mounted;

internal sealed class CartAssemblerMovement : BrittleMovement
{
    public override bool IsAttachedTowards(Level level, BlockPos pos, BlockState state, Direction side)
    {
        return side == Direction.Down;
    }

    public override bool IsSticky(BlockState state, Direction side) => side == Direction.UP;

    public override bool HoldsBlockAbove(BlockState state) => true;

    public override BlockState Capture(Level level, BlockPos pos, BlockState state)
    {
        return CreateMounted.Anchor.Facing(CartAssemblerBlock.GetAxis(state));
    }
}
