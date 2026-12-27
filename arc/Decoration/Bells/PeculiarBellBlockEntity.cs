using ConsolesForever.Blocks.BlockEntities;

namespace ArcCreate.Decoration.Bells;

public sealed class PeculiarBellBlockEntity : TollingBellBlockEntity
{
    public override ulong GetType() => CreateBells.PeculiarType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new PeculiarBellBlockEntity();
        Clone(copy);
        return copy;
    }
}
