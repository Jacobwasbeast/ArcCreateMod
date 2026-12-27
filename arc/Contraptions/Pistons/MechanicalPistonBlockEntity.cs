using System;
using ArcCreate.Contraptions.Linear;
using ArcCreate.Kinetics;
using ArcCreate.Logistics.Filters;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Pistons;

public sealed class MechanicalPistonBlockEntity : LinearMoverBlockEntity
{
    private const string LengthTag = "ExtensionLength";
    private const float LeastStart = 0.5f;

    private int _length;

    protected override int Range => _length;
    protected override int StartOffset => (Moved?.Contraption as PistonContraption)?.StartExtension ?? 0;
    protected override Direction Outward => (Moved?.Contraption as PistonContraption)?.Facing ?? Facing;

    protected override float DirectedSpeed =>
        AxisMath.IsPositive(Outward) == (Outward.Axis == DirectionAxis.Z) ? Speed : -Speed;

    private Direction Facing => FacingKineticBlock.FacingOf(GetState());

    public override ulong GetType() => CreateContraptions.PistonType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new MechanicalPistonBlockEntity();
        Clone(copy);
        CopyMode(copy);
        return copy;
    }

    private protected override FilterSlot? FindModeSlot(Direction side)
    {
        BlockState state = GetState();
        return state.GetBlock() is MechanicalPistonBlock block
            ? FacingSlots.Find(side, Facing, block.GetRotationAxis(state))
            : null;
    }

    protected override bool Assemble()
    {
        Direction facing = Facing;
        bool retracts = DirectedSpeed < 0.0f;
        PistonContraption contraption = PistonContraption.Assemble(Level, Pos, facing, retracts);
        if (contraption == null)
            return false;
        Direction towards = retracts ? facing.GetOpposite() : facing;
        if (PathCheck.IsBlocked(Level, contraption, contraption.Origin.Relative(towards), towards))
            return false;
        _length = contraption.Length;
        float next = contraption.StartExtension + Math.Sign(DirectedSpeed) * LeastStart;
        if (next <= 0.0f || next >= _length)
            return false;
        StartAt(contraption.StartExtension);
        Carry(contraption);
        return true;
    }

    protected override void BeforePlacing()
    {
        BlockState state = GetState();
        if (state.GetBlock() is MechanicalPistonBlock)
            Level.SetBlock(Pos, state.SetValue(MechanicalPistonBlock.State, PistonState.Extended), Block.UpdateAll,
                false);
    }

    protected override void OnBlocked()
    {
        base.OnBlocked();
        if (!Level.IsClientSide && !IsRunning && DirectedSpeed > 0.0f)
            StartOrStop();
    }

    protected override void LoadState(CompoundTag tag)
    {
        base.LoadState(tag);
        _length = tag.GetInt(LengthTag);
    }

    protected override void SaveState(CompoundTag tag)
    {
        base.SaveState(tag);
        tag.PutInt(LengthTag, _length);
    }
}
