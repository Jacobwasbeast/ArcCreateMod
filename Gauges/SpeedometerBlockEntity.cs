using System;
using ArcCreate.Equipment.Goggles.Info;
using ArcCreate.Kinetics;
using ArcCreate.Relays;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks.BlockEntities;

namespace ArcCreate.Gauges;

public sealed class SpeedometerBlockEntity : GaugeBlockEntity
{
    private const float MediumTarget = 0.45f;
    private const float FastTarget = 0.75f;
    private const float FullTarget = 1.125f;
    private const int White = 0xffffff;
    private const float Whiteness = 0.25f;

    public override ulong GetType() => CreateRotation.SpeedometerType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new SpeedometerBlockEntity();
        Clone(copy);
        return copy;
    }

    private protected override void AddGoggleInfo(InfoText text) => GaugeInfo.Add(text, this);

    protected override void OnSpeedChanged(float before)
    {
        base.OnSpeedChanged(before);
        Point(GetTarget(Math.Abs(Speed)), ColourMix.Mix(SpeedLevel.Of(Speed).Colour, White, Whiteness));
    }

    private static float GetTarget(float speed)
    {
        if (speed < KineticSettings.MediumSpeed.Value)
            return speed / KineticSettings.MediumSpeed.Value * MediumTarget;
        if (speed < KineticSettings.FastSpeed.Value)
            return MediumTarget + (speed - KineticSettings.MediumSpeed.Value) /
                (KineticSettings.FastSpeed.Value - KineticSettings.MediumSpeed.Value) * (FastTarget - MediumTarget);
        return FastTarget + (speed - KineticSettings.FastSpeed.Value) /
            (KineticSettings.FastestSpeed.Value - KineticSettings.FastSpeed.Value) * (FullTarget - FastTarget);
    }
}
