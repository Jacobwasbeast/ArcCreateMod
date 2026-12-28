using System;
using ConsolesForever.Items;
using ConsolesForever.Items.Combat;
using ConsolesForever.Nbt;

namespace ArcCreate.Redstone.Links;

internal readonly struct Frequency : IEquatable<Frequency>
{
    private const int NoColour = -1;

    private readonly ItemInstance _stack;
    private readonly Item _item;
    private readonly int _colour;

    internal Frequency(ItemInstance stack)
    {
        if (stack.IsEmpty())
            return;
        _stack = stack.Copy();
        _stack.SetCount(1);
        _item = stack.GetItem();
        _colour = _item is ArmorItem armor && armor.HasCustomColor(stack) ? armor.GetColor(stack) : NoColour;
    }

    internal ItemInstance Stack => _stack ?? ItemInstance.Empty;

    internal static Frequency Load(CompoundTag tag, string name)
    {
        return tag.Contains(name) ? new Frequency(new ItemInstance(tag.GetCompound(name))) : default;
    }

    internal void Save(CompoundTag tag, string name)
    {
        if (_item != null)
            tag.Put(name, _stack.Save(new CompoundTag()));
    }

    public bool Equals(Frequency other) => _item == other._item && _colour == other._colour;

    public override bool Equals(object other) => other is Frequency frequency && Equals(frequency);

    public override int GetHashCode() => _item == null ? 0 : HashCode.Combine(_item, _colour);
}
