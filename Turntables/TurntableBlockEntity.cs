using ArcCreate.Kinetics;
using ArcCreate.Relays;
using ConsolesForever.Blocks.BlockEntities;

namespace ArcCreate.Turntables;

public sealed class TurntableBlockEntity : KineticBlockEntity
{
    public override ulong GetType() => CreateRotation.TurntableType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new TurntableBlockEntity();
        Clone(copy);
        return copy;
    }
}
