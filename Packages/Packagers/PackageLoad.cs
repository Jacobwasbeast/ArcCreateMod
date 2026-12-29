using System;
using System.Collections.Generic;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Packages.Packagers;

internal sealed class PackageLoad
{
    private readonly List<ItemInstance> _stacks = new(PackageContents.Slots);

    internal IReadOnlyList<ItemInstance> Stacks => _stacks;
    internal bool IsEmpty => _stacks.Count == 0;

    internal static bool IsBulky(ItemInstance stack) => !stack.GetItem().CanFitInsideContainerItems();

    internal int CountRoom(ItemInstance stack)
    {
        int most = stack.GetMaxStackSize();
        int room = (PackageContents.Slots - _stacks.Count) * most;
        foreach (ItemInstance held in _stacks)
            if (SimpleContainer.IsSameItem(held, stack))
                room += most - held.GetCount();
        return Math.Min(room, stack.GetCount());
    }

    internal void Add(ItemInstance stack)
    {
        int most = stack.GetMaxStackSize();
        foreach (ItemInstance held in _stacks)
        {
            if (stack.IsEmpty())
                return;
            if (!SimpleContainer.IsSameItem(held, stack))
                continue;
            int moved = Math.Min(most - held.GetCount(), stack.GetCount());
            held.Grow(moved);
            stack.Shrink(moved);
        }

        while (!stack.IsEmpty())
            _stacks.Add(stack.Split(Math.Min(most, stack.GetCount())));
    }

    internal ItemInstance ToBox(Random random)
    {
        return _stacks.Count == 1 && PackageItem.IsPackage(_stacks[0])
            ? _stacks[0]
            : PackageContents.Pack(_stacks, random);
    }
}
