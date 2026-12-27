using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Decoration.Metalwork;

internal sealed class MetalScaffoldItem : BlockItem
{
    private const int SidewaysReach = 7;

    internal MetalScaffoldItem(MetalScaffoldBlock block) : base(block)
    {
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        if (level.GetBlockState(pos).GetBlock() != Block)
            return base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, simulate);
        Direction along = FindDirection(player, direction);
        return FindLast(level, pos, along) is { } last
            ? base.UseOn(player, level, last, hand, along, hitX, hitY, hitZ, simulate)
            : InteractionResult.Fail;
    }

    public override bool MayPlace(Level level, BlockPos pos, Direction direction, Player player,
        ItemInstance itemInstance)
    {
        if (level.GetBlockState(pos).GetBlock() != Block)
            return base.MayPlace(level, pos, direction, player, itemInstance);
        Direction along = FindDirection(player, direction);
        return FindLast(level, pos, along) is { } last &&
               level.GetBlockState(last.Relative(along)).GetMaterial().IsReplaceable();
    }

    private static Direction FindDirection(Player player, Direction face)
    {
        if (player.IsSneaking())
            return face;
        return face == Direction.UP ? player.GetDirection() : Direction.UP;
    }

    private BlockPos? FindLast(Level level, BlockPos pos, Direction along)
    {
        int reach = along.Axis == DirectionAxis.Y ? level.GetMaxBuildHeight() : SidewaysReach;
        for (int steps = 0; steps < reach; steps++)
        {
            BlockPos next = pos.Relative(along);
            if (next.Y < 0 || next.Y >= level.GetMaxBuildHeight())
                return null;
            if (level.GetBlockState(next).GetBlock() != Block)
                return pos;
            pos = next;
        }

        return null;
    }
}
