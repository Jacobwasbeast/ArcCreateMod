using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Machines;

internal sealed class BasinIntake : SimpleContainer
{
    private readonly MachineInventory _inventory;

    internal BasinIntake(MachineInventory inventory) : base("block.create.basin", "", false, inventory.InputCount)
    {
        _inventory = inventory;
    }

    public override ItemInstance GetItem(uint slot) => _inventory.GetItem(slot);

    public override void SetItem(uint slot, ItemInstance item) => _inventory.SetItem(slot, item);

    public override void SetChanged() => _inventory.SetChanged();
}
