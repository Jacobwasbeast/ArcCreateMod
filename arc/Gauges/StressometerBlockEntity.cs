using ArcCreate.Equipment.Goggles.Info;
using ArcCreate.Relays;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Nbt;

namespace ArcCreate.Gauges;

public sealed class StressometerBlockEntity : GaugeBlockEntity
{
    private const float OverstressedTarget = 1.125f;
    private const int Green = 0x00ff00;
    private const int Yellow = 0xffff00;
    private const int Red = 0xff0000;
    private const string StressTag = "NetworkStress";
    private const string CapacityTag = "NetworkCapacity";

    private float? _shownStress;
    private float? _shownCapacity;

    internal float Stress => _shownStress ?? NetworkStress;
    internal float Capacity => _shownCapacity ?? NetworkCapacity;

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
        RequestSync();
    }

    private protected override void AddGoggleInfo(InfoText text) => GaugeInfo.Add(text, this);

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        _shownStress = tag.GetFloat(StressTag);
        _shownCapacity = tag.GetFloat(CapacityTag);
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        base.ToClientTag(tag);
        tag.PutFloat(StressTag, NetworkStress);
        tag.PutFloat(CapacityTag, NetworkCapacity);
        return tag;
    }

    private static int GetColour(float target)
    {
        if (target < 0.5f)
            return ColourMix.Mix(Green, Yellow, target * 2.0f);
        return target < 1.0f ? ColourMix.Mix(Yellow, Red, target * 2.0f - 1.0f) : Red;
    }
}
