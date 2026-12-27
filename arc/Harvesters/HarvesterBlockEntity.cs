using ArcCreate.Contraptions.Actors;
using ConsolesForever.Blocks.BlockEntities;

namespace ArcCreate.Harvesters;

public sealed class HarvesterBlockEntity : BlockEntity, IRollingBlock
{
    private float _rollSpeed;

    float IRollingBlock.RollSpeed
    {
        get => _rollSpeed;
        set => _rollSpeed = value;
    }

    public override ulong GetType() => CreateActors.HarvesterType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new HarvesterBlockEntity();
        Clone(copy);
        return copy;
    }
}
