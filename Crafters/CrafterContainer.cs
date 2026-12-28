using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Crafters;

internal sealed class CrafterContainer : SimpleContainer, IWorldlyContainer
{
    private readonly List<CrafterBlockEntity> _crafters;
    private readonly int[] _slots;

    internal CrafterContainer(List<CrafterBlockEntity> crafters)
        : base("block.create.mechanical_crafter", "", false, crafters.Count)
    {
        _crafters = crafters;
        _slots = new int[crafters.Count];
        for (int i = 0; i < _slots.Length; i++)
            _slots[i] = i;
    }

    internal bool IsCurrent
    {
        get
        {
            foreach (CrafterBlockEntity crafter in _crafters)
                if (!crafter.Level.HasChunkAt(crafter.Pos) || crafter.Level.GetBlockEntity(crafter.Pos) != crafter)
                    return false;
            return _crafters.Count > 0 && _crafters.Count == _crafters[0].Inputs.Count;
        }
    }

    public int[] GetSlotsForFace(Direction face) => _slots;

    public override int GetMaxStackSize() => 1;

    public override bool IsEmpty()
    {
        foreach (CrafterBlockEntity crafter in _crafters)
            if (!crafter.Item.IsEmpty())
                return false;
        return true;
    }

    public override ItemInstance GetItem(uint slot) => _crafters[(int)slot].Item;

    public override ItemInstance RemoveItem(uint slot, int count) => ItemInstance.Empty;

    public override ItemInstance RemoveItemNoUpdate(int slot) => ItemInstance.Empty;

    public override void SetItem(uint slot, ItemInstance item) => _crafters[(int)slot].Fill(item);

    public override void SetChanged()
    {
    }

    public override bool CanPlaceItem(int slot, ItemInstance item) => _crafters[slot].HasRoom;

    public bool CanPlaceItemThroughFace(int slot, ItemInstance item, Direction face) => CanPlaceItem(slot, item);

    public bool CanTakeItemThroughFace(int slot, ItemInstance item, Direction face) => false;

    public override void ClearContent()
    {
        foreach (CrafterBlockEntity crafter in _crafters)
            crafter.Fill(ItemInstance.Empty);
    }

    internal bool Insert(ItemInstance stack)
    {
        bool isTaken = false;
        for (int i = 0; i < _crafters.Count && !stack.IsEmpty(); i++)
        {
            if (!_crafters[i].HasRoom)
                continue;
            _crafters[i].Fill(stack.Split(1));
            isTaken = true;
        }

        return isTaken;
    }
}
