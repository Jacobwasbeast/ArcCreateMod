using ArcCreate.Relays;
using ConsolesForever.Blocks.BlockEntities;

namespace ArcCreate.Gauges;

public sealed class StressometerBlockEntity : GaugeBlockEntity
{
    private const float OverstressedTarget = 1.125f;
    private const int Green = 0x00ff00;
    private const int Yellow = 0xffff00;
    private const int Red = 0xff0000;

    internal float Stress => NetworkStress;
    internal float Capacity => NetworkCapacity;

    public override ulong GetType() => CreateRotation.StressometerType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new StressometerBlockEntity();
        Clone(copy);
        return copy;
    }

    protected override void OnSpeedChanged(float before)
    {
        base.OnSpeedChanged(before);
        if (Speed == 0.0f)
            Point(0.0f, Colour);
        else
            OnNetworkChanged();
    }

    protected override void OnNetworkChanged()
    {
        float target = Overstressed ? OverstressedTarget :
            NetworkCapacity == 0.0f ? 0.0f : NetworkStress / NetworkCapacity;
        Point(target, target > 0.0f ? GetColour(target) : Colour);
    }

    private static int GetColour(float target)
    {
        if (target < 0.5f)
            return ColourMix.Mix(Green, Yellow, target * 2.0f);
        return target < 1.0f ? ColourMix.Mix(Yellow, Red, target * 2.0f - 1.0f) : Red;
    }
}
