using ArcCreate.Kinetics;
using ConsolesForever.Blocks.BlockEntities;

namespace ArcCreate.Relays;

public sealed class RelayBlockEntity : KineticBlockEntity
{
    public override ulong GetType() => CreateMod.RelayType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new RelayBlockEntity();
        Clone(copy);
        return copy;
    }
}
