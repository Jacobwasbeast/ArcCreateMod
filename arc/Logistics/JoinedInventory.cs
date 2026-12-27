using System.Collections.Generic;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Logistics;

internal class JoinedInventory : SimpleContainer, IVersioned
{
    private readonly int _partSize;

    internal JoinedInventory(string name, IReadOnlyList<CountedInventory> parts, int partSize)
        : base(name, "", false, 0)
    {
        Parts = parts;
        _partSize = partSize;
    }

    public int Version
    {
        get
        {
            int version = 0;
            foreach (CountedInventory part in Parts)
                version += part.Version;
            return version;
        }
    }

    protected IReadOnlyList<CountedInventory> Parts { get; }

    public override uint GetContainerSize() => (uint)(Parts.Count * _partSize);

    public override bool IsEmpty()
    {
        foreach (CountedInventory part in Parts)
            if (!part.IsEmpty())
                return false;
        return true;
    }

    public override ItemInstance GetItem(uint slot) => Find(slot).GetItem((uint)(slot % _partSize));

    public override ItemInstance RemoveItem(uint slot, int count)
    {
        return Find(slot).RemoveItem((uint)(slot % _partSize), count);
    }

    public override ItemInstance RemoveItemNoUpdate(int slot)
    {
        return Find((uint)slot).RemoveItemNoUpdate(slot % _partSize);
    }

    public override void SetItem(uint slot, ItemInstance item) => Find(slot).SetItem((uint)(slot % _partSize), item);

    public override void SetChanged()
    {
        foreach (CountedInventory part in Parts)
            part.SetChanged();
    }

    public override void ClearContent()
    {
        foreach (CountedInventory part in Parts)
            part.ClearContent();
        SetChanged();
    }

    private CountedInventory Find(uint slot) => Parts[(int)(slot / _partSize)];
}
