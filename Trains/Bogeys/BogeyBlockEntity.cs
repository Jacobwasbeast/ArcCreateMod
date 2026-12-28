using System;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.BlockEntities;

namespace ArcCreate.Trains.Bogeys;

public sealed class BogeyBlockEntity : BlockEntity, IPosed
{
    private const double DegreesPerRadian = 180.0 / Math.PI;
    private const double FullTurn = 360.0;

    public float Pose { get; set; }

    internal float GetWheelAngle(bool isLarge)
    {
        return (float)(-Pose / BogeyBlock.GetWheelRadius(isLarge) * DegreesPerRadian % FullTurn);
    }

    public override ulong GetType() => CreateBogeys.BogeyType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new BogeyBlockEntity();
        Clone(copy);
        return copy;
    }
}
