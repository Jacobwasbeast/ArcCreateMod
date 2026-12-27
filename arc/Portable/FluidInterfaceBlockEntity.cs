using Arc.Api.Transfer;
using ArcCreate.Contraptions;
using ConsolesForever.Blocks.BlockEntities;

namespace ArcCreate.Portable;

public sealed class FluidInterfaceBlockEntity : InterfaceBlockEntity
{
    private readonly LinkedStorage<FluidVariant> _storage;

    public FluidInterfaceBlockEntity()
    {
        _storage = new LinkedStorage<FluidVariant>(this);
    }

    internal IStorage<FluidVariant> Storage => _storage;

    public override ulong GetType() => CreateActors.FluidInterfaceType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new FluidInterfaceBlockEntity();
        Clone(copy);
        return copy;
    }

    internal override void SetSource(Contraption contraption) => _storage.Source = contraption?.Storage.Fluids;
}
