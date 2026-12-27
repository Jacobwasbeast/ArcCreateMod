using System;
using System.Collections.Generic;
using ArcCreate.Belts;
using ArcCreate.Logistics.Funnels;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Logistics.Ejectors;

internal sealed class FlyingItems
{
    private const string ItemsTag = "LaunchedItems";
    private const string ObstacleTag = "EarlyTarget";
    private const int FirstScan = 3;
    private const double ShortestFlight = 3.0;
    private const double Rebound = 0.25;
    private const double LandingSpeed = 0.5;

    private readonly EjectorBlockEntity _ejector;
    private FlyingItem _tracked;
    private ArcObstacle _obstacle;
    private long _nextScan;

    internal FlyingItems(EjectorBlockEntity ejector)
    {
        _ejector = ejector;
    }

    internal List<FlyingItem> All { get; } = new();

    internal double Duration
    {
        get
        {
            double whole = Math.Max(ShortestFlight, _ejector.Arc.Ticks);
            return _obstacle == null ? whole : Math.Min(_obstacle.Time, whole);
        }
    }

    private Level Level => _ejector.Level;

    internal IBeltTarget FindTarget()
    {
        LaunchArc arc = _ejector.Arc;
        BlockPos pos = _obstacle?.Block ??
                       _ejector.Pos.Above(arc.Rise).Relative(_ejector.Facing, Math.Max(1, arc.Distance));
        return Level.GetBlockEntity(pos) as IBeltTarget;
    }

    internal void Add(ItemInstance stack)
    {
        var item = new FlyingItem(stack);
        All.Add(item);
        if (_tracked != null || Level.GetGameTime() < _nextScan)
            return;
        _nextScan = Level.GetGameTime() + KineticSettings.LaunchScanInterval.Value;
        _tracked = item;
    }

    internal void Tick()
    {
        for (int i = 0; i < All.Count; i++)
        {
            FlyingItem item = All[i];
            bool hit = item == _tracked && FindObstacle(item.Time);
            if (!hit && item.Time <= (int)Duration)
            {
                item.Advance();
                continue;
            }

            All.RemoveAt(i--);
            if (!Level.IsClientSide)
                Land(item);
        }
    }

    internal void DropAll(Direction facing)
    {
        foreach (FlyingItem item in All)
            Drop(item.Stack, _ejector.GetPoint(item.Time, facing), item.Time, facing);
        All.Clear();
    }

    internal void Load(CompoundTag tag)
    {
        _tracked = null;
        All.Clear();
        ListTag items = tag.GetList(ItemsTag, Tag.TagCompound);
        for (int i = 0; i < items.Size(); i++)
            All.Add(FlyingItem.Load(items.GetCompound(i)));
        _obstacle = tag.Contains(ObstacleTag) ? ArcObstacle.Load(tag.GetCompound(ObstacleTag)) : null;
    }

    internal void Save(CompoundTag tag)
    {
        var items = new ListTag();
        foreach (FlyingItem item in All)
            items.Add(item.Save());
        tag.Put(ItemsTag, items);
        if (_obstacle != null)
            tag.Put(ObstacleTag, _obstacle.Save());
    }

    private void Land(FlyingItem item)
    {
        if (item == _tracked)
            _tracked = null;
        ItemInstance left = item.Stack;
        if (FindTarget() is { } target && target.CanReceive(Direction.Down))
        {
            var landed = new BeltItem(left, Level.Random);
            target.Receive(landed, Direction.Down);
            left = landed.Stack;
        }

        if (left.IsEmpty())
            return;
        double time = Duration;
        Direction facing = _ejector.Facing;
        Drop(left, _obstacle == null ? _ejector.GetPoint(time, facing) : (_obstacle.X, _obstacle.Y, _obstacle.Z), time,
            facing);
    }

    private void Drop(ItemInstance stack, (double X, double Y, double Z) at, double time, Direction facing)
    {
        (double motionX, double motionY, double motionZ) = _ejector.Arc.GetMotion(time, facing);
        var dropped = new ItemEntity(Level, at.X, at.Y, at.Z, stack)
        {
            Xd = motionX * LandingSpeed,
            Yd = motionY * LandingSpeed,
            Zd = motionZ * LandingSpeed
        };
        dropped.SetDefaultPickUpDelay();
        Level.AddEntity(dropped);
    }

    private bool FindObstacle(int time)
    {
        if (time < FirstScan)
            return false;
        Direction facing = _ejector.Facing;
        (double x, double y, double z) = _ejector.GetPoint(time, facing);
        (double nextX, double nextY, double nextZ) = _ejector.GetPoint(time + 1, facing);
        HitResult hit = Level.Clip(Vec3.NewTemp(x, y, z), Vec3.NewTemp(nextX, nextY, nextZ), false, true, false,
            false, null, false);
        if (hit is not { Type: HitResultType.Block } || GivesItems(Level.GetBlockState(hit.AsBlockPos)))
        {
            if (_obstacle != null && _obstacle.Time < time + 1)
                _obstacle = null;
            return false;
        }

        Direction side = hit.Direction;
        double reached = Measure(hit.Location.X - x, hit.Location.Y - y, hit.Location.Z - z) /
                         Measure(nextX - x, nextY - y, nextZ - z);
        _obstacle = new ArcObstacle(hit.Location.X + side.StepX * Rebound, hit.Location.Y + side.StepY * Rebound,
            hit.Location.Z + side.StepZ * Rebound, hit.AsBlockPos, (float)(time + reached));
        _ejector.ShareFlight();
        return true;
    }

    private static bool GivesItems(BlockState state)
    {
        return state.GetBlock() is FunnelBlock funnel && !funnel.Collects(state);
    }

    private static double Measure(double x, double y, double z) => Math.Sqrt(x * x + y * y + z * z);
}
