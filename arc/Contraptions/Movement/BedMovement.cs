using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Movement;

internal sealed class BedMovement : BlockMovement
{
    public override bool IsAttachedTowards(Level level, BlockPos pos, BlockState state, Direction side)
    {
        Direction facing = state.GetValue(HorizontalDirectionalBlock.FacingProperty);
        return side == (state.GetValue(BedBlock.Part) == BedBlock.BedHead ? facing.GetOpposite() : facing);
    }
}
