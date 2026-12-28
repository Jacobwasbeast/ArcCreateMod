using System;
using System.Collections.Generic;
using ArcCreate.Packages.Orders;
using ConsolesForever.Items;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Packages.Packagers;

internal sealed class Repacking
{
    private const int MostParts = 1000;

    private readonly Dictionary<int, List<(ItemInstance Box, PackageFragment Part)>> _orders = new();

    internal bool Add(ItemInstance box, PackageFragment part)
    {
        if (!_orders.TryGetValue(part.OrderId, out List<(ItemInstance, PackageFragment)> parts))
            _orders.Add(part.OrderId, parts = new List<(ItemInstance, PackageFragment)>());
        parts.Add((box, part));
        return IsComplete(part.OrderId);
    }

    internal int CountParts(int orderId) => _orders[orderId].Count;

    internal List<CountedItem> Repack(int orderId, Random random)
    {
        string address = "";
        PackageOrder order = null;
        var summary = new ItemSummary();
        foreach ((ItemInstance box, PackageFragment part) in _orders[orderId])
        {
            address = PackageAddress.Read(box);
            if (part.Order is { IsEmpty: false })
                order = part.Order;
            foreach (ItemInstance stack in PackageContents.Read(box))
                summary.Add(stack);
        }

        List<CountedItem> packages = order == null ? new List<CountedItem>() : PackCrafts(summary, order, random);
        PackRest(summary, order != null && packages.Count == 0 ? order.Stacks : Array.Empty<CountedItem>(), packages,
            random);
        for (int i = 0; i < packages.Count; i++)
        {
            ItemInstance box = packages[i].Stack;
            PackageAddress.Write(box, address);
            if (PackageFragment.Of(box) == null)
                new PackageFragment(orderId, 0, true, 0, true, i == packages.Count - 1 ? order : null).Write(box);
        }

        return packages;
    }

    private static List<CountedItem> PackCrafts(ItemSummary summary, PackageOrder order, Random random)
    {
        var packages = new List<CountedItem>();
        foreach (CraftOrder craft in order.Crafts)
        {
            int made = 0;
            while (made < craft.Count && TakePattern(summary, craft.Pattern))
                made++;
            var stacks = new List<ItemInstance>();
            foreach (CountedItem item in craft.Pattern)
                if (!item.Stack.IsEmpty())
                    stacks.Add(item.ToStack(1));
            ItemInstance box = PackageContents.Pack(stacks, random);
            new PackageFragment(random.NextInt(), 0, true, 0, true, PackageOrder.OfPattern(craft.Pattern)).Write(box);
            packages.Add(new CountedItem(box, made));
        }

        return packages;
    }

    private static bool TakePattern(ItemSummary summary, IReadOnlyList<CountedItem> pattern)
    {
        int taken = 0;
        for (; taken < pattern.Count; taken++)
        {
            ItemInstance ingredient = pattern[taken].Stack;
            if (ingredient.IsEmpty())
                continue;
            if (summary.CountOf(ingredient) <= 0)
                break;
            summary.Add(ingredient, -1);
        }

        if (taken == pattern.Count)
            return true;
        while (--taken >= 0)
            if (!pattern[taken].Stack.IsEmpty())
                summary.Add(pattern[taken].Stack, 1);
        return false;
    }

    private static void PackRest(ItemSummary summary, IReadOnlyList<CountedItem> wanted, List<CountedItem> packages,
        Random random)
    {
        var stacks = new List<ItemInstance>();
        foreach (CountedItem target in wanted)
            foreach (CountedItem item in summary.All)
                if (item.Is(target.Stack))
                    TakeStacks(item, target.Count, stacks);
        foreach (CountedItem item in summary.All)
            TakeStacks(item, item.Count, stacks);
        for (int from = 0; from < stacks.Count; from += PackageContents.Slots)
        {
            int count = Math.Min(PackageContents.Slots, stacks.Count - from);
            packages.Add(new CountedItem(PackageContents.Pack(stacks.GetRange(from, count), random), 1));
        }
    }

    private static void TakeStacks(CountedItem item, int most, List<ItemInstance> stacks)
    {
        for (int left = Math.Min(most, item.Count); left > 0;)
        {
            int count = Math.Min(left, item.Stack.GetMaxStackSize());
            stacks.Add(item.ToStack(count));
            left -= count;
            item.Count -= count;
        }
    }

    private bool IsComplete(int orderId)
    {
        bool isLastLink = false;
        for (int link = 0; link < MostParts && !isLastLink; link++)
            if (!HasWholeLink(_orders[orderId], link, out isLastLink))
                return false;
        return true;
    }

    private static bool HasWholeLink(List<(ItemInstance Box, PackageFragment Part)> parts, int link,
        out bool isLastLink)
    {
        isLastLink = false;
        for (int index = 0; index < MostParts; index++)
        {
            if (parts.Find(entry => entry.Part.Link == link && entry.Part.Index == index).Part is not { } part)
                return false;
            isLastLink = part.IsLastLink;
            if (part.IsLast)
                return true;
        }

        return true;
    }
}
