using System;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Equipment.Blueprints;

internal sealed class BlueprintCraft
{
    private const int NoSlot = -1;

    private readonly Player _player;
    private readonly BlueprintSection _section;
    private readonly int[] _taken;
    private readonly int[] _picks = new int[BlueprintSection.GridSize];
    private readonly CraftingContainer _table = BlueprintTable.Make();
    private Recipe _recipe;
    private int _made;

    internal BlueprintCraft(Player player, BlueprintSection section)
    {
        _player = player;
        _section = section;
        _taken = new int[player.Inventory.GetContainerSize()];
    }

    internal ItemInstance Result { get; private set; } = ItemInstance.Empty;
    internal bool IsUnknown { get; private set; }
    private Inventory Inventory => _player.Inventory;

    internal bool TryNext()
    {
        Result = ItemInstance.Empty;
        if (!PickAll())
            return false;
        _recipe ??= BlueprintTable.FindRecipe(_table, _player.Level);
        IsUnknown = _recipe == null;
        if (IsUnknown || !_recipe.Matches(_table, _player.Level))
            return false;
        ItemInstance result = _recipe.Assemble(_table);
        if (result.IsEmpty() || result.GetCount() + _made > result.GetMaxStackSize())
            return false;
        _made += result.GetCount();
        Result = result;
        return true;
    }

    internal ItemInstance GetPicked(int slot) => _table.GetItem((uint)slot);

    internal bool IsMissing(int slot) => _section.Asks(slot) && _picks[slot] == NoSlot;

    internal void Finish()
    {
        foreach (int slot in _picks)
            if (slot != NoSlot)
                Inventory.RemoveItem((uint)slot, 1);
        Array.Clear(_taken);
        Result.OnCraftedBy(_player.Level, _player, 1);
        var left = _recipe.GetRemainingItems(_table);
        Inventory.PlaceItemBackInInventory(_player.Level, Result);
        for (uint slot = 0; slot < left.Size(); slot++)
            if (!left.OpIndex(slot).IsEmpty())
                Inventory.PlaceItemBackInInventory(_player.Level, left.OpIndex(slot));
    }

    private bool PickAll()
    {
        bool isComplete = true;
        for (int slot = 0; slot < BlueprintSection.GridSize; slot++)
        {
            _picks[slot] = _section.Asks(slot) ? Pick(slot) : NoSlot;
            isComplete &= !IsMissing(slot);
        }

        return isComplete;
    }

    private int Pick(int gridSlot)
    {
        _table.SetItem((uint)gridSlot, ItemInstance.Empty);
        for (int slot = 0; slot < _taken.Length; slot++)
        {
            ItemInstance stack = Inventory.GetItem((uint)slot);
            if (stack.IsEmpty() || stack.GetCount() <= _taken[slot] || !_section.Accepts(gridSlot, stack))
                continue;
            _taken[slot]++;
            ItemInstance picked = stack.Copy();
            picked.SetCount(1);
            _table.SetItem((uint)gridSlot, picked);
            return slot;
        }

        return NoSlot;
    }
}
