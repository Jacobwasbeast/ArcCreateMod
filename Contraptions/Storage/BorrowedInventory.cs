using ArcCreate.Logistics;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Contraptions.Storage;

internal sealed class BorrowedInventory : CountedInventory
{
    private const string TitleKey = "container.minecart";

    private readonly IContainer _owner;

    internal BorrowedInventory(IContainer owner) : base(TitleKey, (int)owner.GetContainerSize())
    {
        _owner = owner;
    }

    protected override bool ChangesElsewhere => true;

    public override ItemInstance GetItem(uint slot) => _owner.GetItem(slot);

    public override ItemInstance RemoveItem(uint slot, int count) => _owner.RemoveItem(slot, count);

    public override ItemInstance RemoveItemNoUpdate(int slot) => _owner.RemoveItemNoUpdate(slot);

    public override void SetItem(uint slot, ItemInstance item) => _owner.SetItem(slot, item);

    public override void SetChanged()
    {
        base.SetChanged();
        _owner.SetChanged();
    }
}
