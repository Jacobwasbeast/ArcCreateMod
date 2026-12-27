using ConsolesForever.Blocks.BlockEntities;

namespace ArcCreate.Trains.Bogeys;

public sealed class BogeyBlockEntity : BlockEntity
{
    public override ulong GetType() => CreateBogeys.BogeyType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new BogeyBlockEntity();
        Clone(copy);
        return copy;
    }
}
