using ConsolesForever.Blocks.BlockEntities;

namespace ArcCreate.Harvesters;

public sealed class HarvesterBlockEntity : BlockEntity
{
    public override ulong GetType() => CreateActors.HarvesterType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new HarvesterBlockEntity();
        Clone(copy);
        return copy;
    }
}
