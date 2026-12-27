using System;
using ArcCreate.Advancements;
using ArcCreate.Kinetics;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Fans;

public sealed class FanBlockEntity : KineticBlockEntity
{
    private const float ShortestReach = 3.0f;

    private int _untilRebuild;

    public FanBlockEntity()
    {
        Current = new AirCurrent(this);
    }

    internal static int LongestPush => KineticSettings.FanPush.Value;

    internal AirCurrent Current { get; }
    internal Direction Facing => FacingKineticBlock.FacingOf(GetState());
    internal bool IsPushing => Speed > 0.0f == (Facing.AxisDirection == AxisDirection.Positive);

    internal float FreeReach
    {
        get
        {
            float share = Math.Min(Math.Abs(Speed) / KineticSettings.FanFullSpeed.Value, 1.0f);
            int longest = IsPushing ? KineticSettings.FanPush.Value : KineticSettings.FanPull.Value;
            return ShortestReach + share * (longest - ShortestReach);
        }
    }

    public override ulong GetType() => CreateMod.FanType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new FanBlockEntity();
        Clone(copy);
        return copy;
    }

    internal void OnNeighborChanged()
    {
        ScheduleRebuild();
        BlowThroughChute();
    }

    protected override void OnSpeedChanged(float before)
    {
        base.OnSpeedChanged(before);
        ScheduleRebuild();
        BlowThroughChute();
    }

    protected override void TickClient() => Blow();

    protected override void TickServer()
    {
        base.TickServer();
        if (IsRemoved())
            return;
        float before = Current.Reach;
        Blow();
        if (Current.Reach != before)
            RequestSync();
    }

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        ScheduleRebuild();
    }

    private void ScheduleRebuild() => _untilRebuild = 0;

    private void BlowThroughChute()
    {
        if (!Level.IsClientSide)
            FanBlock.BlowThrough(Level, Pos, Facing);
    }

    private void Blow()
    {
        if (_untilRebuild-- <= 0)
        {
            _untilRebuild = KineticSettings.FanCheckInterval.Value;
            Current.Rebuild();
            if (Current.Reach > 0.0f)
                AndesiteAdvancements.EncasedFan.AwardTo(this);
        }

        if (Speed != 0.0f)
            Current.Tick();
    }
}
