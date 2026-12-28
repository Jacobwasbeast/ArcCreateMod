using System;
using System.Collections.Generic;
using ArcCreate.ChainConveyors.Packages;
using ArcCreate.Kinetics;
using ArcCreate.Relays;
using ArcCreate.Settings.Server;
using ArcCreate.Worlds;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.ChainConveyors;

public sealed class ChainConveyorBlockEntity : KineticBlockEntity
{
    private const string LinksTag = "Connections";
    private const float SpeedPerBlock = 360.0f;
    private const float FullTurn = 360.0f;
    private const float WheelRadius = 1.5f;
    private const double ViewDistance = 256.0;

    private readonly List<BlockPos> _offsets = new();
    private ChainLink[] _links;
    private bool _isReversed;
    private bool _checkNeeded = true;

    public ChainConveyorBlockEntity()
    {
        Boxes = new ChainBoxes(this);
    }

    internal ChainBoxes Boxes { get; }
    internal bool KeepsChains { get; set; }
    internal bool IsFull => _offsets.Count >= KineticSettings.MostChains.Value;
    internal float BlocksPerTick => Math.Abs(Speed) / SpeedPerBlock;
    internal float DegreesPerTick => Speed / SpeedPerBlock / (MathF.PI * WheelRadius) * FullTurn;

    internal bool IsReversed
    {
        get
        {
            if (Speed != 0.0f && Speed < 0.0f != _isReversed)
            {
                _isReversed = !_isReversed;
                _links = null;
            }

            return _isReversed;
        }
    }

    internal ChainLink[] Links
    {
        get
        {
            bool reversed = IsReversed;
            if (_links != null)
                return _links;
            var links = new ChainLink[_offsets.Count];
            for (int i = 0; i < links.Length; i++)
                links[i] = new ChainLink(Pos, _offsets[i], reversed);
            return _links = links;
        }
    }

    public override ulong GetType() => CreateRotation.ChainConveyorType.GetGameType();

    public override double GetViewDistance() => ViewDistance * ViewDistance;

    public override BlockEntity Clone()
    {
        var copy = new ChainConveyorBlockEntity();
        Clone(copy);
        copy._offsets.AddRange(_offsets);
        return copy;
    }

    internal bool IsLinkedTo(BlockPos offset) => _offsets.Contains(offset);

    internal ChainLink FindLink(BlockPos offset)
    {
        foreach (ChainLink link in Links)
            if (link.Offset == offset)
                return link;
        return null;
    }

    internal void LinkTo(ChainConveyorBlockEntity other)
    {
        Add(other.Pos - Pos);
        other.Add(Pos - other.Pos);
    }

    internal void ShowLink(BlockPos offset, bool isLinked)
    {
        _offsets.Remove(offset);
        if (isLinked)
            _offsets.Add(offset);
        _links = null;
    }

    internal void Unlink(BlockPos offset)
    {
        ChainPackets.SendBreak(Level, Pos, FindLink(offset));
        if (FindOther(offset) is { } other)
            other.Remove(BlockPos.Zero - offset);
        Remove(offset);
    }

    internal void BreakAll()
    {
        Boxes.DropAll();
        foreach (ChainLink link in Links)
        {
            if (!KeepsChains)
                Drop(link);
            ChainPackets.SendBreak(Level, Pos, link);
            FindOther(link.Offset)?.Remove(BlockPos.Zero - link.Offset);
        }
    }

    internal void OnBoxesChanged()
    {
        if (Level.IsClientSide)
            return;
        MarkUnsaved();
        RequestSync();
    }

    internal int CountChains()
    {
        int count = 0;
        foreach (BlockPos offset in _offsets)
            count += ChainLink.GetCost(offset);
        return count;
    }

    internal override void AddFarNeighbours(List<BlockPos> neighbours)
    {
        foreach (BlockPos offset in _offsets)
            neighbours.Add(Pos + offset);
    }

    internal override float GetLinkRatio(KineticBlockEntity other)
    {
        return other is ChainConveyorBlockEntity && IsLinkedTo(other.Pos - Pos) ? 1.0f : 0.0f;
    }

    protected override void TickClient()
    {
        Boxes.Tick();
        ChainBoxMotions.Follow(this);
    }

    protected override void TickServer()
    {
        Boxes.Tick();
        if (_checkNeeded)
        {
            _checkNeeded = false;
            RemoveBroken();
        }

        base.TickServer();
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        LoadLinks(tag);
        Boxes.Load(tag);
    }

    public override CompoundTag Save(CompoundTag tag) => SaveAll(base.Save(tag), false);

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        LoadLinks(tag);
        Boxes.Load(tag);
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        return ClientTag.Fit(SaveAll(base.ToClientTag(tag), true));
    }

    private void Add(BlockPos offset)
    {
        DetachNeighbours();
        _offsets.Add(offset);
        Refresh();
    }

    private void Remove(BlockPos offset)
    {
        DetachNeighbours();
        Boxes.Drop(offset);
        _offsets.Remove(offset);
        Refresh();
    }

    private void Refresh()
    {
        _links = null;
        ScheduleConnect();
        RequestSync();
        MarkUnsaved();
    }

    private void RemoveBroken()
    {
        for (int i = _offsets.Count - 1; i >= 0; i--)
        {
            BlockPos offset = _offsets[i];
            if (Level.HasChunkAt(Pos + offset) && FindOther(offset)?.IsLinkedTo(BlockPos.Zero - offset) != true)
                Remove(offset);
        }
    }

    private ChainConveyorBlockEntity FindOther(BlockPos offset)
    {
        return Level.GetBlockEntity(Pos + offset) as ChainConveyorBlockEntity;
    }

    private void Drop(ChainLink link)
    {
        foreach (Vec3 point in link.GetPointsAlongBoth(Pos, ChainLink.GetCost(link.Offset)))
            Level.AddEntity(new ItemEntity(Level, point.X, point.Y, point.Z, new ItemInstance(ChainSupply.Chain)));
    }

    private void LoadLinks(CompoundTag tag)
    {
        _offsets.Clear();
        ListTag offsets = tag.GetList(LinksTag, Tag.TagCompound);
        for (int i = 0; i < offsets.Size(); i++)
            _offsets.Add(NbtUtils.ReadBlockPos(offsets.GetCompound(i)));
        _links = null;
    }

    private CompoundTag SaveAll(CompoundTag tag, bool isForClient)
    {
        var offsets = new ListTag();
        foreach (BlockPos offset in _offsets)
            offsets.Add(NbtUtils.WriteBlockPos(offset));
        tag.Put(LinksTag, offsets);
        Boxes.Save(tag, isForClient);
        return tag;
    }
}
