using System;
using ArcCreate.Advancements;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Fans;

public sealed class FanBlockEntity : KineticBlockEntity
{
    private const int RebuildInterval = 30;
    private const float FullSpeed = 256.0f;
    private const float ShortestReach = 3.0f;
    private const float LongestReach = 20.0f;

    private int _untilRebuild;

    public FanBlockEntity()
    {
        Current = new AirCurrent(this);
    }

    internal AirCurrent Current { get; }
    internal Direction Facing => FacingKineticBlock.FacingOf(GetState());
    internal bool IsPushing => Speed > 0.0f == (Facing.AxisDirection == AxisDirection.Positive);

    internal float FreeReach => ShortestReach +
                                Math.Min(Math.Abs(Speed) / FullSpeed, 1.0f) * (LongestReach - ShortestReach);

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
            _untilRebuild = RebuildInterval;
            Current.Rebuild();
            if (Current.Reach > 0.0f)
                AndesiteAdvancements.EncasedFan.AwardTo(this);
        }

        if (Speed != 0.0f)
            Current.Tick();
    }
}
