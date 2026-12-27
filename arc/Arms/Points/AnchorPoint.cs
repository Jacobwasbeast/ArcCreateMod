using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Arms.Points;

internal sealed class AnchorPoint : ArmPoint
{
    private const int FullCharge = 4;

    internal AnchorPoint(ArmPointType type, Level level, BlockPos pos) : base(type, level, pos)
    {
    }

    internal override int CountRoom(ItemInstance stack)
    {
        return stack.GetItem() == Item.ByBlock(Blocks.Glowstone) && RespawnAnchorBlock.GetCharge(State) < FullCharge
            ? 1
            : 0;
    }

    internal override ItemInstance Deposit(ItemInstance stack)
    {
        if (CountRoom(stack) == 0)
            return stack;
        RespawnAnchorBlock.AddCharge(Level, Pos, State);
        stack.Shrink(1);
        return stack;
    }
}
