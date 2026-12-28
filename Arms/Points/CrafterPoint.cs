using System;
using ArcCreate.Crafters;
using ArcCreate.Kinetics;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Arms.Points;

internal sealed class CrafterPoint : ArmPoint
{
    private const double Depth = 0.5;

    internal CrafterPoint(ArmPointType type, Level level, BlockPos pos) : base(type, level, pos)
    {
    }

    protected override Direction Claw => HorizontalKineticBlock.FacingOf(State).GetOpposite();
    protected override Vec3 Target => GetMiddle(Depth);

    internal override ItemInstance Take(Func<ItemInstance, int> countWanted, bool simulate)
    {
        if (CrafterInputs.Find(Level, Pos) is not { } crafter || crafter.Item.IsEmpty() ||
            countWanted(crafter.Item) <= 0)
            return ItemInstance.Empty;
        ItemInstance stack = crafter.Item;
        if (!simulate)
            crafter.Fill(ItemInstance.Empty);
        return stack;
    }
}
