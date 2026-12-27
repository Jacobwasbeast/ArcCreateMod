using System;
using System.Collections.Generic;
using ArcCreate.Equipment.Blueprints;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcCreate.Rendering.Equipment;

internal sealed class BlueprintPreview
{
    private const int LargestStack = 64;

    private readonly List<ItemInstance> _asked = new();
    private BlueprintSection _section;
    private bool _repeats;
    private int _inventory;

    internal List<ItemInstance> Held { get; } = new();
    internal List<MissingIngredient> Missing { get; } = new();
    internal ItemInstance Result { get; private set; } = ItemInstance.Empty;
    internal bool IsCraftable { get; private set; }

    internal void Update(Player player, BlueprintSection section)
    {
        int inventory = Summarize(player.Inventory);
        bool repeats = player.IsSneaking();
        if (section == _section && repeats == _repeats && inventory == _inventory)
            return;
        _section = section;
        _repeats = repeats;
        _inventory = inventory;
        Rebuild(new BlueprintCraft(player, section), section);
    }

    private void Rebuild(BlueprintCraft craft, BlueprintSection section)
    {
        Held.Clear();
        Missing.Clear();
        _asked.Clear();
        Result = ItemInstance.Empty;
        IsCraftable = craft.TryNext();
        for (int slot = 0; slot < BlueprintSection.GridSize; slot++)
            if (craft.IsMissing(slot))
                Add(_asked, section.Items.OpIndex((uint)slot));
        foreach (ItemInstance stack in _asked)
            Missing.Add(new MissingIngredient(stack));
        AddPicked(craft);
        if (!IsCraftable)
        {
            if (!craft.IsUnknown)
                Result = section.Display;
            return;
        }

        Result = craft.Result.Copy();
        while (_repeats && craft.TryNext())
        {
            Result.Grow(craft.Result.GetCount());
            AddPicked(craft);
        }
    }

    private void AddPicked(BlueprintCraft craft)
    {
        for (int slot = 0; slot < BlueprintSection.GridSize; slot++)
            Add(Held, craft.GetPicked(slot));
    }

    private static void Add(List<ItemInstance> stacks, ItemInstance added)
    {
        if (added.IsEmpty())
            return;
        foreach (ItemInstance stack in stacks)
        {
            if (!stack.SameItem(added) || !ItemInstance.TagMatches(stack, added) ||
                stack.GetCount() >= Math.Min(stack.GetMaxStackSize(), LargestStack))
                continue;
            stack.Grow(1);
            return;
        }

        stacks.Add(added.Copy());
    }

    private static int Summarize(Inventory inventory)
    {
        var hash = new HashCode();
        uint size = inventory.GetContainerSize();
        for (uint slot = 0; slot < size; slot++)
        {
            ItemInstance stack = inventory.GetItem(slot);
            if (stack.IsEmpty())
                continue;
            hash.Add(slot);
            hash.Add(Item.GetId(stack.GetItem()));
            hash.Add(stack.AuxValue);
            hash.Add(stack.GetCount());
        }

        return hash.ToHashCode();
    }
}
