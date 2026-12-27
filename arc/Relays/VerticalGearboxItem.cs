using ArcCreate.Kinetics;
using ConsolesForever.Items;

namespace ArcCreate.Relays;

public sealed class VerticalGearboxItem : KineticItem
{
    private const string Description = "item.create.vertical_gearbox";

    public VerticalGearboxItem(KineticBlock gearbox) : base(gearbox)
    {
    }

    public override string GetDescriptionId(int auxValue) => Description;

    public override string GetDescriptionId(ItemInstance itemInstance) => Description;
}
