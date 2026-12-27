using System.Collections.Generic;
using Arc.Api.Networking;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Targets;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Server;

namespace ArcCreate.Trains.Signals;

internal sealed class SignalBoundary : EdgePoint
{
    private const string BlocksTag = "Blocks";
    private const string PosTag = "Pos";
    private const string PowerTag = "Power";
    private const string GroupTag = "Group";
    private const string ModeTag = "Mode";
    private const string StateTag = "State";
    private const string UpdateTag = "Update";

    private static readonly bool[] s_sides = { true, false };

    private readonly Sides<Dictionary<BlockPos, bool>> _blocks =
        new(new Dictionary<BlockPos, bool>(), new Dictionary<BlockPos, bool>());

    private readonly Sides<long> _groups = new(0L, 0L);
    private readonly Sides<bool> _needsUpdate = new(true, true);
    private readonly Sides<SignalMode> _modes = new(SignalMode.Entry, SignalMode.Entry);
    private readonly Sides<SignalState> _states = new(SignalState.Invalid, SignalState.Invalid);
    private readonly Sides<List<SignalFacing>> _following = new(null, null);

    internal override EdgePointKind Kind => EdgePointKind.Signal;

    internal override bool CanMerge => true;

    internal long GetGroup(TrackNode side) => _groups[IsPrimary(side)];

    internal long GetGroup(bool isFirst) => _groups[isFirst];

    internal override bool CanPass(TrackNode side) => _blocks[IsPrimary(side)].Count > 0;

    internal override bool CanShareWith(EdgePointKind kind, bool isForward) => kind == EdgePointKind.Signal;

    internal override void Attach(ITrackTargeting block, bool isForward)
    {
        if (block is not SignalBlockEntity signal)
            return;
        Dictionary<BlockPos, bool> blocks = _blocks[isForward];
        if (blocks.Count == 0)
            _modes[isForward] = signal.Mode;
        blocks[signal.Pos] = signal.IsForced;
    }

    internal override void Detach(Railway railway, BlockPos pos)
    {
        _blocks[true].Remove(pos);
        _blocks[false].Remove(pos);
        if (_blocks[true].Count == 0 && _blocks[false].Count == 0)
            Remove(railway);
        else
            railway.MarkChanged();
    }

    internal override void Invalidate(Railway railway)
    {
        Level level = MinecraftServer.Instance.GetLevel(Ends.First.Dimension);
        foreach (bool isFirst in s_sides)
        {
            foreach (BlockPos pos in new List<BlockPos>(_blocks[isFirst].Keys))
                InvalidateBlock(level, pos);
            railway.RemoveGroup(_groups[isFirst]);
        }
    }

    internal override void Leave(TrackGraph graph)
    {
        foreach (bool isFirst in s_sides)
        {
            _needsUpdate[isFirst] = false;
            graph.Railway.RemoveGroup(_groups[isFirst]);
            SignalPropagator.Release(graph, this, isFirst);
        }
    }

    internal override void Tick(TrackGraph graph, bool isBeforeTrains)
    {
        foreach (bool isFirst in s_sides)
        {
            if (!isBeforeTrains)
            {
                UpdateState(graph, isFirst);
                continue;
            }

            if (!_needsUpdate[isFirst])
                continue;
            _needsUpdate[isFirst] = false;
            SignalPropagator.Spread(graph, this, isFirst);
            _following[isFirst] = null;
        }
    }

    internal void SetGroup(Railway railway, bool isFirst, long group)
    {
        long previous = _groups[isFirst];
        long opposite = _groups[!isFirst];
        _groups[isFirst] = group;
        if (opposite == 0L)
            return;
        if (railway.FindGroup(opposite) is { } other)
        {
            other.RemoveAdjacent(previous);
            if (group != 0L)
                other.AddAdjacent(group);
        }

        railway.FindGroup(group)?.AddAdjacent(opposite);
    }

    internal void Join(Railway railway, TrackNode side, long group)
    {
        bool isFirst = IsPrimary(side);
        SetGroup(railway, isFirst, group);
        _needsUpdate[isFirst] = false;
        _following[isFirst] = null;
    }

    internal void RequestUpdate(TrackNode side) => _needsUpdate[IsPrimary(side)] = true;

    internal bool IsForcedRed(TrackNode side) => IsForcedRed(IsPrimary(side));

    internal SignalState GetState(BlockPos pos)
    {
        foreach (bool isFirst in s_sides)
            if (_blocks[isFirst].ContainsKey(pos))
                return _states[isFirst];
        return SignalState.Invalid;
    }

    internal SignalState GetState(TrackNode side) => _states[IsPrimary(side)];

    internal SignalMode GetMode(BlockPos pos) => _modes[_blocks[true].ContainsKey(pos)];

    internal SignalMode GetMode(bool isFirst) => _modes[isFirst];

    internal SignalMode GetMode(TrackNode side) => _modes[IsPrimary(side)];

    internal void SwitchMode(BlockPos pos)
    {
        _modes[_blocks[true].ContainsKey(pos)] =
            GetMode(pos) == SignalMode.Entry ? SignalMode.Cross : SignalMode.Entry;
    }

    internal void SetForced(BlockPos pos, bool isForced)
    {
        foreach (bool isFirst in s_sides)
            if (_blocks[isFirst].ContainsKey(pos))
                _blocks[isFirst][pos] = isForced;
    }

    internal SignalMarker GetMarker(BlockPos pos)
    {
        foreach (bool isFirst in s_sides)
            foreach (BlockPos first in _blocks[isFirst].Keys)
            {
                if (!first.Equals(pos))
                    return SignalMarker.None;
                return _blocks[!isFirst].Count == 0 ? SignalMarker.Single : SignalMarker.Double;
            }

        return SignalMarker.None;
    }

    internal void LinkGroups(Railway railway)
    {
        SignalGroup first = railway.FindGroup(_groups[true]);
        SignalGroup second = railway.FindGroup(_groups[false]);
        if (first == null || second == null)
            return;
        first.AddAdjacent(second.Id);
        second.AddAdjacent(first.Id);
    }

    internal override void Save(CompoundTag tag)
    {
        base.Save(tag);
        foreach (bool isFirst in s_sides)
        {
            string side = isFirst ? "1" : "2";
            var blocks = new ListTag();
            foreach ((BlockPos pos, bool isForced) in _blocks[isFirst])
            {
                var block = new CompoundTag();
                block.PutLong(PosTag, pos.CompressBlockPos());
                block.PutBoolean(PowerTag, isForced);
                blocks.Add(block);
            }

            tag.Put(BlocksTag + side, blocks);
            tag.PutLong(GroupTag + side, _groups[isFirst]);
            tag.PutBoolean(UpdateTag + side, _needsUpdate[isFirst]);
            tag.PutByte(ModeTag + side, (byte)_modes[isFirst]);
            tag.PutByte(StateTag + side, (byte)_states[isFirst]);
        }
    }

    internal override void Write(PacketByteBuf buffer)
    {
        base.Write(buffer);
        buffer.WriteLong(_groups[true]).WriteLong(_groups[false]);
    }

    internal override void Read(PacketByteBuf buffer)
    {
        base.Read(buffer);
        _groups[true] = buffer.ReadLong();
        _groups[false] = buffer.ReadLong();
    }

    protected override void LoadPlaced(CompoundTag tag)
    {
        foreach (bool isFirst in s_sides)
        {
            string side = isFirst ? "1" : "2";
            ListTag blocks = tag.GetList(BlocksTag + side, Tag.TagCompound);
            for (int i = 0; i < blocks.Size(); i++)
            {
                CompoundTag block = blocks.GetCompound(i);
                _blocks[isFirst][BlockPos.DecompressBlockPos(block.GetLong(PosTag))] = block.GetBoolean(PowerTag);
            }

            _groups[isFirst] = tag.GetLong(GroupTag + side);
            _needsUpdate[isFirst] = tag.GetBoolean(UpdateTag + side);
            _modes[isFirst] = (SignalMode)tag.GetByte(ModeTag + side);
            _states[isFirst] = (SignalState)tag.GetByte(StateTag + side);
        }
    }

    internal bool IsForcedRed(bool isFirst)
    {
        foreach (bool isForced in _blocks[isFirst].Values)
            if (isForced)
                return true;
        return false;
    }

    private void UpdateState(TrackGraph graph, bool isFirst)
    {
        if (_blocks[isFirst].Count > 0)
            _states[isFirst] = FindState(graph, isFirst);
    }

    private SignalState FindState(TrackGraph graph, bool isFirst)
    {
        long id = _groups[isFirst];
        if (id == _groups[!isFirst] || graph.Railway.FindGroup(id) is not { } group)
            return SignalState.Invalid;
        if (IsForcedRed(isFirst) || group.IsOccupiedUnless(this))
            return SignalState.Red;
        return _modes[isFirst] == SignalMode.Cross ? FollowSignals(graph, isFirst) : SignalState.Green;
    }

    private SignalState FollowSignals(TrackGraph graph, bool isFirst)
    {
        _following[isFirst] ??= SignalPropagator.FindFollowing(graph, this, isFirst);
        bool areAllFree = true;
        bool areAllTaken = true;
        foreach (SignalFacing next in _following[isFirst])
        {
            if (graph.FindPoint(next.Id) is not SignalBoundary signal)
            {
                _following[isFirst] = null;
                return SignalState.Invalid;
            }

            if (signal._blocks[next.IsFirst].Count == 0)
                continue;
            SignalState state = signal._states[next.IsFirst];
            areAllFree &= state is SignalState.Green or SignalState.Invalid;
            areAllTaken &= state == SignalState.Red;
        }

        if (areAllFree)
            return SignalState.Green;
        return areAllTaken ? SignalState.Red : SignalState.Yellow;
    }
}
