using ArcCreate.Relays;
using ConsolesForever.Blocks.BlockEntities;

namespace ArcCreate.Generators.Wheels;

public sealed class LargeWaterWheelBlockEntity : WaterWheelBlockEntity
{
    protected override int Size => 2;

    public override ulong GetType() => CreateRotation.LargeWaterWheelType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new LargeWaterWheelBlockEntity();
        Clone(copy);
        return copy;
    }
}
