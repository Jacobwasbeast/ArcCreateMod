using ArcCreate.Burners;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Arms.Points;

internal sealed class BurnerPoint : ArmPoint
{
    internal BurnerPoint(ArmPointType type, Level level, BlockPos pos) : base(type, level, pos)
    {
    }

    internal override int CountRoom(ItemInstance stack)
    {
        return Level.GetBlockEntity(Pos) is BurnerBlockEntity burner && burner.NeedsFuel(stack) ? 1 : 0;
    }

    internal override ItemInstance Deposit(ItemInstance stack)
    {
        if (CountRoom(stack) == 0 || Level.GetBlockEntity(Pos) is not BurnerBlockEntity burner ||
            !burner.AddFuel(stack))
            return stack;
        Item remainder = stack.GetItem().CraftingRemainingItem;
        stack.Shrink(1);
        if (remainder == null)
            return stack;
        if (stack.IsEmpty())
            return new ItemInstance(remainder);
        Block.PopResource(Level, Pos, new ItemInstance(remainder));
        return stack;
    }
}
