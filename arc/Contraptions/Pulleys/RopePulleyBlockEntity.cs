using System;
using System.Collections.Generic;
using ArcCreate.Contraptions.Linear;
using ArcCreate.Contraptions.Movement;
using ArcCreate.Logistics.Filters;
using ArcCreate.Redstone.Detectors;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Pulleys;

public sealed class RopePulleyBlockEntity : LinearMoverBlockEntity, IMovedBlockEntity, IMeasured
{
    private const string LeaderTag = "MirrorParent";
    private const string FollowersTag = "MirrorChildren";
    private const string NeedsContraptionTag = "NeedsContraption";
    private const int LowestRope = 1;
    private const float HalfTick = 0.5f;
    private const int PartsPerPos = 3;
    private const double ViewDistance = RopeLine.MostRope * (double)RopeLine.MostRope;

    private readonly List<BlockPos> _followers = new();
    private BlockPos? _leader;
    private bool _needsContraption;

    protected override int Range => Math.Clamp(Pos.Y - LowestRope, 0, RopeLine.MostRope);
    protected override int StartOffset => (Moved?.Contraption as PulleyContraption)?.StartLength ?? 0;
    protected override Direction Outward => Direction.Down;
    protected override bool NeedsContraption => _needsContraption;
    protected override bool IsPassive => _leader != null;

    int IMeasured.LowestAmount => 0;

    int IMeasured.HighestAmount => Pos.Y;

    int IMeasured.Amount => Pos.Y - (int)GetOffset(HalfTick);

    string IMeasured.AmountKey => "create.gui.threshold_switch.pulley_y_level";

    private ControlledContraptionEntity Carried => _leader is BlockPos leader
        ? (Level.GetBlockEntity(leader) as RopePulleyBlockEntity)?.Moved
        : Moved;

    public override ulong GetType() => CreateContraptions.RopePulleyType.GetGameType();

    public override double GetViewDistance() => ViewDistance;

    public override BlockEntity Clone()
    {
        var copy = new RopePulleyBlockEntity();
        Clone(copy);
        CopyMode(copy);
        return copy;
    }

    private protected override FilterSlot? FindModeSlot(Direction side)
    {
        return side == Direction.UP ? FacingSlots.FindTop() : null;
    }

    internal override float GetOffset(float partialTicks)
    {
        return Carried is { Contraption: PulleyContraption contraption } carried
            ? (float)(contraption.Anchor.Y - (carried.YOld + (carried.Y - carried.YOld) * partialTicks))
            : base.GetOffset(partialTicks);
    }

    protected override bool Assemble()
    {
        int length = RopeLine.Measure(Level, Pos);
        bool lowers = DirectedSpeed > 0.0f;
        if (lowers ? length >= Range : length <= 0)
            return false;
        PulleyContraption contraption = PulleyContraption.Assemble(Level, Pos, length);
        bool hasBlocks = contraption.Blocks.Count > 0;
        if (lowers && hasBlocks &&
            PathCheck.IsBlocked(Level, contraption, contraption.Origin.Below(), Direction.Down))
            return false;
        _needsContraption = hasBlocks;
        RopeLine.Remove(Level, Pos, length);
        StartAt(length);
        if (!hasBlocks)
            return true;
        Carry(contraption);
        LeadOthers(contraption);
        return true;
    }

    private void LeadOthers(PulleyContraption contraption)
    {
        foreach (BlockPos local in contraption.GetLeading(Level, Direction.UP))
        {
            if (local.Y != 0)
                continue;
            BlockPos below = local + contraption.Origin;
            var pos = new BlockPos(below.X, Pos.Y, below.Z);
            if (pos == Pos || Level.GetBlockEntity(pos) is not RopePulleyBlockEntity { IsRunning: false } other)
                continue;
            _followers.Add(pos);
            other.Follow(Pos);
        }
    }

    private void Follow(BlockPos leader)
    {
        int length = RopeLine.Measure(Level, Pos);
        RopeLine.Remove(Level, Pos, length);
        _leader = leader;
        StartAt(length);
    }

    private void StopFollowing(float offset)
    {
        StartAt(offset);
        Disassemble();
        _leader = null;
        RequestSync();
    }

    protected override void BeforePlacing()
    {
        SnapToCell();
        foreach (BlockPos pos in _followers)
            if (Level.GetBlockEntity(pos) is RopePulleyBlockEntity other && other._leader == Pos)
                other.StopFollowing(Offset);
        _followers.Clear();
        if (GetState().GetBlock() is RopePulleyBlock)
            RopeLine.Lay(Level, Pos, (int)Offset);
    }

    protected override void OnCellChanged()
    {
        if (Level.IsClientSide || Moved != null || DirectedSpeed <= 0.0f)
            return;
        BlockPos below = Pos.Below((int)(Offset + BasicMovement) + 1);
        BlockState state = Level.GetBlockState(below);
        BlockMovement movement = BlockMovement.Of(state);
        if (!movement.IsNecessary(Level, below, state) || movement.IsBrittle(state))
            return;
        Disassemble();
        StartOrStop();
    }

    void IMovedBlockEntity.OnPlacedByContraption(StructureTransform transform)
    {
        if (transform.IsTilted)
            OnLineBroken();
    }

    protected override void LoadState(CompoundTag tag)
    {
        base.LoadState(tag);
        _needsContraption = tag.GetBoolean(NeedsContraptionTag);
        _leader = tag.Contains(LeaderTag) ? BlockPos.DecompressBlockPos(tag.GetLong(LeaderTag)) : null;
        _followers.Clear();
        int[] parts = tag.GetIntArray(FollowersTag);
        for (int i = 0; i + PartsPerPos <= parts.Length; i += PartsPerPos)
            _followers.Add(new BlockPos(parts[i], parts[i + 1], parts[i + 2]));
    }

    protected override void SaveState(CompoundTag tag)
    {
        base.SaveState(tag);
        tag.PutBoolean(NeedsContraptionTag, _needsContraption);
        if (_leader is BlockPos leader)
            tag.PutLong(LeaderTag, leader.CompressBlockPos());
        if (_followers.Count == 0)
            return;
        int[] parts = new int[_followers.Count * PartsPerPos];
        for (int i = 0; i < _followers.Count; i++)
        {
            parts[i * PartsPerPos] = _followers[i].X;
            parts[i * PartsPerPos + 1] = _followers[i].Y;
            parts[i * PartsPerPos + 2] = _followers[i].Z;
        }

        tag.PutIntArray(FollowersTag, parts);
    }
}
