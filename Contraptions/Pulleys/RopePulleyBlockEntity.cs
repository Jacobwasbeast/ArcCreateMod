using System;
using ArcCreate.Advancements;
using ArcCreate.Contraptions.Linear;
using ArcCreate.Contraptions.Movement;
using ArcCreate.Logistics.Filters;
using ArcCreate.Redstone.Detectors;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Pulleys;

public sealed class RopePulleyBlockEntity : LinearMoverBlockEntity, IMovedBlockEntity, IMeasured
{
    private const string NeedsContraptionTag = "NeedsContraption";
    private const int LowestRope = 1;
    private const float DeepLength = 200.0f;
    private const float HalfTick = 0.5f;
    private const double ViewDistance = 384.0 * 384.0;

    private readonly PulleyGroup _group = new();
    private bool _needsContraption;

    protected override int Range => Math.Clamp(Pos.Y - LowestRope, 0, ContraptionSettings.LongestRope.Value);
    protected override int StartOffset => (Moved?.Contraption as PulleyContraption)?.StartLength ?? 0;
    protected override Direction Outward => Direction.Down;
    protected override bool NeedsContraption => _needsContraption;
    protected override bool IsPassive => _group.Leader != null;

    int IMeasured.LowestAmount => 0;

    int IMeasured.HighestAmount => Pos.Y;

    int IMeasured.Amount => Pos.Y - (int)GetOffset(HalfTick);

    string IMeasured.AmountKey => "create.gui.threshold_switch.pulley_y_level";

    private ControlledContraptionEntity Carried => _group.Leader is BlockPos leader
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

    protected override void TickServer()
    {
        float before = Offset;
        base.TickServer();
        if (before < DeepLength && Offset >= DeepLength)
            AndesiteAdvancements.DeepestPulley.AwardTo(this);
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
        _group.Gather(Level, contraption, Pos, TryLead);
        return true;
    }

    private bool TryLead(BlockPos pos)
    {
        if (Level.GetBlockEntity(pos) is not RopePulleyBlockEntity { IsRunning: false } other)
            return false;
        other.Follow(Pos);
        return true;
    }

    private void Follow(BlockPos leader)
    {
        int length = RopeLine.Measure(Level, Pos);
        RopeLine.Remove(Level, Pos, length);
        _group.Leader = leader;
        StartAt(length);
    }

    private void StopFollowing(float offset)
    {
        StartAt(offset);
        Disassemble();
        _group.Leader = null;
        RequestSync();
    }

    protected override void BeforePlacing()
    {
        SnapToCell();
        foreach (BlockPos pos in _group.Release())
            if (Level.GetBlockEntity(pos) is RopePulleyBlockEntity other && other._group.Leader == Pos)
                other.StopFollowing(Offset);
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
        _group.Load(tag);
    }

    protected override void SaveState(CompoundTag tag)
    {
        base.SaveState(tag);
        tag.PutBoolean(NeedsContraptionTag, _needsContraption);
        _group.Save(tag);
    }
}
