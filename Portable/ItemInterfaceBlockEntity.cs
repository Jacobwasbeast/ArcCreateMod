using Arc.Api.Transfer;
using ArcCreate.Contraptions;
using ConsolesForever.Blocks.BlockEntities;

namespace ArcCreate.Portable;

public sealed class ItemInterfaceBlockEntity : InterfaceBlockEntity
{
    private readonly LinkedItems _storage;

    public ItemInterfaceBlockEntity()
    {
        _storage = new LinkedItems(this);
    }

    internal IStorage<ItemVariant> Storage => _storage;

    public override ulong GetType() => CreateActors.ItemInterfaceType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new ItemInterfaceBlockEntity();
        Clone(copy);
        return copy;
    }

    internal override void SetSource(Contraption contraption) => _storage.Source = contraption?.Storage.AllItems;
}
