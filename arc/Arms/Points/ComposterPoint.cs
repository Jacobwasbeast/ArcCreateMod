using System;
using ArcCreate.Logistics;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Arms.Points;

internal sealed class ComposterPoint : ArmPoint
{
    private IWorldlyContainer _container;

    internal ComposterPoint(ArmPointType type, Level level, BlockPos pos) : base(type, level, pos)
    {
    }

    private IWorldlyContainer Bin =>
        _container ??= (State.GetBlock() as IWorldlyContainerHolder)?.GetContainer(State, Level, Pos);

    internal override int CountRoom(ItemInstance stack)
    {
        return Bin is { } bin ? ContainerSlots.Insert(bin, stack, Direction.UP, true) : 0;
    }

    internal override ItemInstance Deposit(ItemInstance stack)
    {
        if (Bin is { } bin)
            stack.Shrink(ContainerSlots.Insert(bin, stack, Direction.UP, false));
        _container = null;
        return stack;
    }

    internal override ItemInstance Take(Func<ItemInstance, int> countWanted, bool simulate)
    {
        ItemInstance taken = Bin is { } bin
            ? ContainerSlots.Take(bin, Direction.Down, countWanted, simulate)
            : ItemInstance.Empty;
        if (!simulate)
            _container = null;
        return taken;
    }

    protected override void OnStateChanged() => _container = null;
}
