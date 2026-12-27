using ArcCreate.Contraptions.Movement;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Stickers;

internal sealed class StickerMovement : BlockMovement
{
    public override bool IsAttachedTowards(Level level, BlockPos pos, BlockState state, Direction side)
    {
        return StickerBlock.IsExtended(state) && side == StickerBlock.FacingOf(state);
    }

    public override bool IsNotSupportive(BlockState state, Direction side)
    {
        return !StickerBlock.IsExtended(state) && side == StickerBlock.FacingOf(state);
    }

    public override bool IsSticky(BlockState state, Direction side) => side == StickerBlock.FacingOf(state);

    public override void AddLinked(StructureSearch search, BlockPos pos, BlockState state)
    {
        if (!StickerBlock.IsExtended(state))
            return;
        Direction facing = StickerBlock.FacingOf(state);
        BlockPos front = pos.Relative(facing);
        BlockState held = search.Level.GetBlockState(front);
        if (!Of(held).IsNotSupportive(held, facing.GetOpposite()))
            search.Add(front);
    }
}
