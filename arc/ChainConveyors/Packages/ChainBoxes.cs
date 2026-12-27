using System;
using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Packages;
using ArcCreate.Ponder.Levels;
using ArcCreate.Settings.Server;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Math;

namespace ArcCreate.ChainConveyors.Packages;

internal sealed class ChainBoxes
{
    private const int LookAhead = 4;
    private const double LoopRadius = 0.875;
    private const double LoopHeight = 6.0 / 16.0;
    private const double FallHeight = 0.5;
    private const float WheelRoom = 22.0f / 16.0f;
    private const float QuarterTurn = 90.0f;
    private const float HalfTurn = 180.0f;
    private const string LoopTag = "LoopingPackages";
    private const string LanesTag = "TravellingPackages";

    private readonly ChainConveyorBlockEntity _conveyor;
    private readonly ChainLane _loop = new(null);
    private readonly List<ChainLane> _lanes = new();
    private readonly Dictionary<BlockPos, ChainPort> _ports = new();
    private bool _wasReversed;

    internal ChainBoxes(ChainConveyorBlockEntity conveyor)
    {
        _conveyor = conveyor;
    }

    internal ChainRoutes Routes { get; } = new();
    internal ChainLane Loop => _loop;
    internal List<ChainLane> Lanes => _lanes;

    private Level Level => _conveyor.Level;
    private bool HasRoom => _loop.Boxes.Count + _lanes.Count < LogisticsSettings.ConveyorPackages.Value;

    internal bool HasRoomFor(BlockPos? link) => link is { } offset ? FindOther(offset)?.HasRoom == true : HasRoom;

    internal bool Add(ChainBox box, BlockPos? link)
    {
        if (link is { } offset && !_conveyor.IsLinkedTo(offset))
            return false;
        (link is { } lane ? FindLane(lane) ?? AddLane(lane) : _loop).Boxes.Add(box);
        _conveyor.OnBoxesChanged();
        return true;
    }

    internal void SendAlong(BlockPos link)
    {
        foreach (ChainBox box in _loop.Boxes)
        {
            box.Position = 0.0f;
            Add(box, link);
        }

        _loop.Boxes.Clear();
    }

    internal float Clamp(float position, BlockPos? link)
    {
        return link is { } offset
            ? Math.Clamp(position, 0.0f, _conveyor.FindLink(offset)?.Length ?? 0.0f)
            : LoopAngle.Wrap(position);
    }

    internal ItemInstance FindLooping(Predicate<ItemInstance> accepts)
    {
        foreach (ChainBox box in _loop.Boxes)
            if (accepts(box.Item))
                return box.Item;
        return ItemInstance.Empty;
    }

    internal ItemInstance Take(BlockPos? link, float position)
    {
        ChainLane lane = link is { } offset ? FindLane(offset) : _loop;
        if (lane == null)
            return ItemInstance.Empty;
        ChainBox nearest = null;
        float best = float.MaxValue;
        foreach (ChainBox box in lane.Boxes)
        {
            float distance = Math.Abs(link == null
                ? LoopAngle.GetDifference(box.Position, position)
                : box.Position - position);
            if (distance > best)
                continue;
            best = distance;
            nearest = box;
        }

        if (nearest == null)
            return ItemInstance.Empty;
        lane.Boxes.Remove(nearest);
        _conveyor.OnBoxesChanged();
        return nearest.Item;
    }

    internal void SetPort(BlockPos offset, ChainPort port)
    {
        _ports[offset] = port;
        Routes.AddPort(port.Address, port.Link ?? BlockPos.Zero);
    }

    internal void RemovePort(BlockPos offset, string address)
    {
        _ports.Remove(offset);
        if (address != null)
            Routes.RemovePort(address);
    }

    internal Vector3d? FindPoint(float position, BlockPos? link)
    {
        Vec3 point = link is { } offset
            ? _conveyor.FindLink(offset)?.GetPoint(position)
            : LoopAngle.GetPoint(_conveyor.Pos, position, LoopRadius, LoopHeight);
        return point == null ? null : new Vector3d(point.X, point.Y, point.Z);
    }

    internal float GetYaw(ChainBox box, BlockPos? link)
    {
        if (link is not { } offset)
            return Mth.WrapDegrees(box.Position) + (_conveyor.IsReversed ? HalfTurn : 0.0f);
        return Mth.WrapDegrees((_conveyor.FindLink(offset)?.Yaw ?? 0.0f) - QuarterTurn);
    }

    internal void Tick()
    {
        bool isServer = !Level.IsClientSide;
        if (isServer)
            ShareRoutes();
        if (_conveyor.Speed == 0.0f)
            return;
        if (_wasReversed != _conveyor.IsReversed)
            Flip();
        foreach (ChainLane lane in _lanes)
            if (lane.Boxes.Count > 0 && _conveyor.FindLink(lane.Link.Value) is { } link)
                Travel(lane, link, isServer);
        if (_loop.Boxes.Count > 0)
            Circle(isServer);
    }

    internal void Drop(BlockPos offset)
    {
        if (FindLane(offset) is not { } lane)
            return;
        _lanes.Remove(lane);
        Drop(lane);
    }

    internal void DropAll()
    {
        Drop(_loop);
        foreach (ChainLane lane in _lanes)
            Drop(lane);
    }

    internal void Load(CompoundTag tag)
    {
        _wasReversed = _conveyor.IsReversed;
        _loop.Load(tag, LoopTag);
        _lanes.Clear();
        ListTag lanes = tag.GetList(LanesTag, Tag.TagCompound);
        for (int i = 0; i < lanes.Size(); i++)
            _lanes.Add(ChainLane.Load(lanes.GetCompound(i)));
    }

    internal void Save(CompoundTag tag, bool isForClient)
    {
        tag.Put(LoopTag, _loop.SaveBoxes(isForClient));
        var lanes = new ListTag();
        foreach (ChainLane lane in _lanes)
            lanes.Add(lane.Save(isForClient));
        tag.Put(LanesTag, lanes);
    }

    private void ShareRoutes()
    {
        Routes.Tick();
        if (!Routes.IsNews)
            return;
        foreach (ChainLink link in _conveyor.Links)
            if (FindOther(link.Offset) is { } other)
                Routes.AdvertiseTo(link.Offset, other.Routes);
        Routes.Settle();
    }

    private void Flip()
    {
        _wasReversed = _conveyor.IsReversed;
        foreach (ChainLane lane in _lanes)
        {
            BlockPos offset = lane.Link.Value;
            if (lane.Boxes.Count == 0 || FindOther(offset) is not { } other)
                continue;
            float length = (float)ChainLink.GetSpan(offset) - WheelRoom;
            for (int i = 0; i < lane.Boxes.Count; i++)
            {
                ChainBox box = lane.Boxes[i];
                if (box.HasFlipped)
                    continue;
                box.HasFlipped = true;
                box.Position = length - box.Position;
                other.Add(box, BlockPos.Zero - offset);
                lane.Boxes.RemoveAt(i--);
            }
        }

        _conveyor.OnBoxesChanged();
    }

    private void Travel(ChainLane lane, ChainLink link, bool isServer)
    {
        float step = _conveyor.BlocksPerTick;
        for (int i = 0; i < lane.Boxes.Count; i++)
        {
            ChainBox box = lane.Boxes[i];
            box.HasFlipped = false;
            float before = box.Position;
            box.Position = Math.Min(link.Length, before + step);
            if (!isServer)
                continue;
            float ahead = Math.Min(link.Length, box.Position + step * LookAhead);
            if (IsCaught(box, before, ahead, link.Offset) || IsPassedOn(box, link))
                lane.Boxes.RemoveAt(i--);
        }
    }

    private bool IsCaught(ChainBox box, float before, float ahead, BlockPos link)
    {
        foreach (KeyValuePair<BlockPos, ChainPort> entry in _ports)
        {
            ChainPort port = entry.Value;
            if (port.Link == link && before <= port.Position && ahead >= port.Position &&
                IsCaught(box, entry.Key, port.Address, box.Position >= port.Position))
                return true;
        }

        return false;
    }

    private bool IsPassedOn(ChainBox box, ChainLink link)
    {
        if (box.Position < link.Length || FindOther(link.Offset) is not { } other)
            return false;
        box.Position = link.ArrivalAngle;
        other.Add(box, null);
        _conveyor.OnBoxesChanged();
        return true;
    }

    private void Circle(bool isServer)
    {
        float step = _conveyor.DegreesPerTick;
        for (int i = 0; i < _loop.Boxes.Count; i++)
        {
            ChainBox box = _loop.Boxes[i];
            box.HasFlipped = false;
            float before = box.Position;
            box.Position = LoopAngle.Wrap(before + step);
            if (isServer && (IsCaughtOnLoop(box, before, LoopAngle.Wrap(box.Position + step * LookAhead)) ||
                             Level is not SceneLevel && Leaves(box, before)))
                _loop.Boxes.RemoveAt(i--);
        }
    }

    private bool IsCaughtOnLoop(ChainBox box, float before, float ahead)
    {
        foreach (KeyValuePair<BlockPos, ChainPort> entry in _ports)
        {
            ChainPort port = entry.Value;
            if (port.Link != null)
                continue;
            bool isThere = IsCrossed(port.Position, before, box.Position);
            if ((isThere || IsCrossed(port.Position, before, ahead)) &&
                IsCaught(box, entry.Key, port.Address, isThere))
                return true;
        }

        return false;
    }

    private bool Leaves(ChainBox box, float before)
    {
        foreach (ChainLink link in _conveyor.Links)
        {
            if (!IsCrossed(link.Angle, before, box.Position) ||
                FindOther(link.Offset)?._loop.Boxes.Count >=
                LogisticsSettings.ConveyorPackages.Value || Routes.FindExit(box.Item) != link.Offset)
                continue;
            box.Position = 0.0f;
            Add(box, link.Offset);
            return true;
        }

        return false;
    }

    private bool IsCaught(ChainBox box, BlockPos port, string address, bool isThere)
    {
        BlockPos pos = _conveyor.Pos + port;
        if (!PackageAddress.Matches(box.Item, address) || !Level.HasChunkAt(pos) ||
            Level.GetBlockEntity(pos) is not IChainPort catcher)
            return false;
        if (!isThere)
        {
            catcher.Expect();
            return false;
        }

        if (!catcher.Catch(box.Item))
            return false;
        _conveyor.OnBoxesChanged();
        return true;
    }

    private bool IsCrossed(float target, float before, float now)
    {
        return LoopAngle.IsCrossed(target, before, now, _conveyor.IsReversed);
    }

    private ChainLane AddLane(BlockPos link)
    {
        var lane = new ChainLane(link);
        _lanes.Add(lane);
        return lane;
    }

    private ChainLane FindLane(BlockPos link)
    {
        foreach (ChainLane lane in _lanes)
            if (lane.Link == link)
                return lane;
        return null;
    }

    private ChainBoxes FindOther(BlockPos offset)
    {
        BlockPos pos = _conveyor.Pos + offset;
        return Level.HasChunkAt(pos) ? (Level.GetBlockEntity(pos) as ChainConveyorBlockEntity)?.Boxes : null;
    }

    private void Drop(ChainLane lane)
    {
        foreach (ChainBox box in lane.Boxes)
        {
            if (FindPoint(box.Position, lane.Link) is { } point)
                Level.AddEntity(new PackageEntity(Level, point.X, point.Y - FallHeight, point.Z, box.Item));
        }

        lane.Boxes.Clear();
    }
}
