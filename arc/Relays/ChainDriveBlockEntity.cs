using ArcCreate.Kinetics;
using ConsolesForever.Blocks.BlockEntities;

namespace ArcCreate.Relays;

public class ChainDriveBlockEntity : KineticBlockEntity
{
    protected virtual float Ratio => 1.0f;

    public override ulong GetType() => CreateRotation.ChainDriveType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new ChainDriveBlockEntity();
        Clone(copy);
        return copy;
    }

    internal override float GetLinkRatio(KineticBlockEntity other)
    {
        return other is ChainDriveBlockEntity drive && AxisMath.Straight(other.Pos - Pos) is { } side &&
               GetState().GetBlock() is ChainDriveBlock && other.GetState().GetBlock() is ChainDriveBlock &&
               ChainDriveBlock.IsLinked(GetState(), other.GetState(), side)
            ? Ratio / drive.Ratio
            : 0.0f;
    }
}
