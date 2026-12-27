using System;
using System.Collections.Generic;
using ArcCreate.Belts;
using ArcCreate.Fans;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Logistics.Chutes;

internal sealed class ChuteAir
{
    private const string PullTag = "Pull";
    private const string PushTag = "Push";
    private const string ReachTag = "BottomAirFlowDistance";
    private const int RebuildInterval = 30;
    private const int SearchInterval = 5;
    private const float SpeedPerBlock = 64.0f;
    private const float Fastest = 20.0f;
    private const float Gravity = 4.0f;
    private const float TicksPerSecond = 20.0f;
    private const float ReachStep = 32.0f;
    private const int LongestReach = 3;
    private const double SearchInset = 0.05;
    private const double SearchMargin = 0.45;
    private const float TunnelDrag = 1.0f;
    private const float OutletDrag = 0.5f;
    private const float InletDrag = 2.0f;
    private const float DataScale = 1000.0f;

    private readonly ChuteBlockEntity _chute;
    private readonly Predicate<ItemInstance> _accepts;
    private IItemCarrier _below;
    private float _depthBelow;
    private int _untilRebuild;
    private int _untilSearch;

    internal ChuteAir(ChuteBlockEntity chute)
    {
        _chute = chute;
        _accepts = chute.Accepts;
    }

    internal float Pull { get; private set; }
    internal float Push { get; private set; }
    internal float Reach { get; private set; }

    internal float Motion
    {
        get
        {
            float motion = (Push + Pull) / SpeedPerBlock;
            return (Math.Clamp(motion, -Fastest, Fastest) - (motion <= 0.0f ? Gravity : 0.0f)) / TicksPerSecond;
        }
    }

    private Level Level => _chute.Level;
    private BlockPos Pos => _chute.Pos;

    internal void ScheduleRebuild() => _untilRebuild = 0;

    internal void Connect()
    {
        UpdatePull();
        if (ChuteLinks.FindTarget(Level, Pos, _chute.State) is { } target)
            target.Air.SpreadPush();
        else
            UpdatePush(1);
    }

    internal void Disconnect(BlockState state)
    {
        if (ChuteLinks.FindTarget(Level, Pos, state) is { } target)
        {
            target.Air.UpdatePull();
            target.Air.SpreadPush();
        }

        SpreadPush();
    }

    internal void UpdatePull()
    {
        float pull = FindFan(Direction.UP) is { } fan ? fan.Speed : 0.0f;
        if (pull == 0.0f)
            foreach (Direction source in ChuteLinks.Sources)
                pull += ChuteLinks.FindInput(Level, Pos, source)?.Air.Pull ?? 0.0f;
        if (pull == Pull)
            return;
        Pull = pull;
        OnChanged();
        ChuteLinks.FindTarget(Level, Pos, _chute.State)?.Air.UpdatePull();
    }

    internal void UpdatePush(int branches)
    {
        float push = FindFan(Direction.Down)?.Speed ??
                     (ChuteLinks.FindTarget(Level, Pos, _chute.State)?.Air.Push ?? 0.0f) / branches;
        if (push == Push)
            return;
        Push = push;
        OnChanged();
        SpreadPush();
    }

    internal void Tick(bool opensDown, float motion)
    {
        if (_untilRebuild-- <= 0)
        {
            _untilRebuild = RebuildInterval;
            Rebuild(opensDown && motion > 0.0f);
        }

        if (motion <= 0.0f || !opensDown || !_chute.Item.IsEmpty())
            return;
        if (!_chute.IsActive)
            return;
        if (_untilSearch-- <= 0)
        {
            _untilSearch = SearchInterval;
            CatchDropped();
        }

        if (_below == null || !_chute.Item.IsEmpty())
            return;
        ItemInstance taken = _below.TakeCentred(_accepts);
        if (!taken.IsEmpty())
            _chute.SetItem(taken, -_depthBelow);
    }

    internal void Show(BaseChuteBlock block, BlockState state, float motion)
    {
        if (Pull == 0.0f && Push == 0.0f)
            return;
        bool rises = motion > 0.0f;
        float speed = Math.Abs(motion);
        if (rises && block.IsOpen(state) && !Collision.Exists(Level, Pos.Above()))
            Show(1.0f, 2.0f, speed, OutletDrag);
        if (block.FacingOf(state) != Direction.Down)
            return;
        if (block.HasWindow(state))
            Show(rises ? 0.0f : 1.0f, rises ? 1.0f : 0.0f, speed, TunnelDrag);
        if (!rises && !Collision.Exists(Level, Pos.Below()))
            Show(0.0f, -1.0f, speed, OutletDrag);
        if (!rises || Reach <= 0.0f || !_chute.IsActive)
            return;
        Show(-Reach, 0.0f, speed, InletDrag);
        Show(-Reach, 0.0f, speed, InletDrag);
    }

    internal void Load(CompoundTag tag)
    {
        Pull = tag.GetFloat(PullTag);
        Push = tag.GetFloat(PushTag);
        Reach = tag.GetFloat(ReachTag);
    }

    internal void Save(CompoundTag tag)
    {
        tag.PutFloat(PullTag, Pull);
        tag.PutFloat(PushTag, Push);
        tag.PutFloat(ReachTag, Reach);
    }

    private void SpreadPush()
    {
        int branches = ChuteLinks.CountInputs(Level, Pos);
        foreach (Direction source in ChuteLinks.Sources)
            ChuteLinks.FindInput(Level, Pos, source)?.Air.UpdatePush(branches);
    }

    private void OnChanged()
    {
        ScheduleRebuild();
        _chute.MarkChanged();
    }

    private FanBlockEntity FindFan(Direction side)
    {
        return Level.GetBlockEntity(Pos.Relative(side)) is FanBlockEntity fan && !fan.IsRemoved() &&
               fan.Facing == side.GetOpposite()
            ? fan
            : null;
    }

    private void Rebuild(bool pullsUp)
    {
        _below = null;
        float reach = 0.0f;
        if (pullsUp && BaseChuteBlock.FindFacing(Level.GetBlockState(Pos.Below())) == null)
        {
            float speed = Pull - Push;
            reach = speed < ReachStep ? speed / ReachStep : speed < ReachStep * 2.0f ? 1.0f :
                speed < ReachStep * 4.0f ? 2.0f : LongestReach;
            if (reach > 0.0f)
                reach = AirReach.Measure(Level, Pos, Direction.Down, reach);
            reach = Math.Max(reach, 0.0f);
        }

        for (int depth = 1; pullsUp && _below == null && depth <= reach + 1.0f; depth++)
        {
            _below = Level.GetBlockEntity(Pos.Below(depth)) as IItemCarrier;
            _depthBelow = depth - 1;
        }

        if (reach == Reach)
            return;
        Reach = reach;
        _chute.MarkChanged();
    }

    private void CatchDropped()
    {
        AABB box = AABB.NewTemp(Pos.X + SearchInset, Pos.Y - Reach - SearchMargin, Pos.Z + SearchInset,
            Pos.X + 1.0 - SearchInset, Pos.Y + SearchMargin, Pos.Z + 1.0 - SearchInset);
        List<Entity> found = Level.GetEntitiesOfClass(typeof(ItemEntity), box);
        foreach (Entity entity in found)
        {
            var dropped = (ItemEntity)entity;
            if (dropped.Removed || !_chute.Accepts(dropped.GetItem()))
                continue;
            float height = (float)((dropped.BoundingBox.MinY + dropped.BoundingBox.MaxY) / 2.0 - Pos.Y);
            _chute.SetItem(dropped.GetItem().Copy(), height);
            dropped.Remove();
            return;
        }
    }

    private void Show(float from, float to, float speed, float drag)
    {
        if (Level.Random.NextFloat() >= 2.0f * speed)
            return;
        double x = Pos.X + 0.25 + Level.Random.NextFloat() * 0.5;
        double z = Pos.Z + 0.25 + Level.Random.NextFloat() * 0.5;
        Level.AddParticle(CreateMod.ChuteAir, x, Pos.Y + from, z, 0.0, to - from, 0.0,
            new[] { (int)(drag * DataScale), (int)(speed * DataScale) });
    }
}
