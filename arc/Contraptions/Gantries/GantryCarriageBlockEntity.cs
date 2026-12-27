using ArcCreate.Advancements;
using ArcCreate.Contraptions.Linear;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Gantries;

public sealed class GantryCarriageBlockEntity : KineticBlockEntity, IAssembler
{
    private bool _startsNextTick;

    internal AssemblyException Error { get; private set; }
    AssemblyException IAssembler.Error => Error;

    public override ulong GetType() => CreateContraptions.GantryCarriageType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new GantryCarriageBlockEntity();
        Clone(copy);
        return copy;
    }

    internal override float GetLinkRatio(KineticBlockEntity other)
    {
        return other is GantryShaftBlockEntity shaft ? GetPinionRatio(shaft) : 0.0f;
    }

    internal float GetPinionRatio(GantryShaftBlockEntity shaft)
    {
        BlockState shaftState = shaft.GetState();
        Direction pinion = FacingKineticBlock.FacingOf(GetState());
        if (shaft.Pos != Pos.Relative(pinion.GetOpposite()) || !shaftState.GetValue(GantryShaftBlock.Powered))
            return 0.0f;
        Direction along = FacingKineticBlock.FacingOf(shaftState);
        return AxisMath.IsPositive(along) != IsMirrored(along.Axis, pinion) ? 1.0f : -1.0f;
    }

    private static bool IsMirrored(DirectionAxis shaft, Direction pinion)
    {
        if (shaft == DirectionAxis.Y)
            return pinion == Direction.North || pinion == Direction.East;
        return shaft == DirectionAxis.X
            ? pinion == Direction.Down || pinion == Direction.South
            : pinion == Direction.UP || pinion == Direction.West;
    }

    internal void StartIfReady()
    {
        if (FindShaft() is { CanMoveCarriage: true })
            _startsNextTick = true;
    }

    private GantryShaftBlockEntity FindShaft()
    {
        Direction facing = FacingKineticBlock.FacingOf(GetState());
        return Level.GetBlockEntity(Pos.Relative(facing.GetOpposite())) as GantryShaftBlockEntity;
    }

    protected override void TickServer()
    {
        base.TickServer();
        if (IsRemoved() || !_startsNextTick)
            return;
        _startsNextTick = false;
        if (FindShaft() is { CanMoveCarriage: true } shaft)
            Assemble(shaft);
    }

    private void Assemble(GantryShaftBlockEntity shaft)
    {
        GantryContraption contraption;
        try
        {
            contraption = GantryContraption.Assemble(Level, Pos, FacingKineticBlock.FacingOf(GetState()));
            Error = null;
            RequestSync();
        }
        catch (AssemblyException error)
        {
            Error = error;
            RequestSync();
            return;
        }

        Direction along = FacingKineticBlock.FacingOf(shaft.GetState());
        Direction towards = shaft.CarriageSpeed < 0.0f ? along.GetOpposite() : along;
        if (PathCheck.IsBlocked(Level, contraption, Pos.Relative(towards), towards))
            return;
        StructureMover.Take(Level, contraption);
        var moved = new GantryContraptionEntity(Level, contraption, along);
        moved.SetPos(Pos.X, Pos.Y, Pos.Z);
        moved.Follow(shaft);
        Level.AddEntity(moved);
        ContraptionSounds.PlayAssembled(Level, Pos);
        if (contraption.BreaksBlocks)
            AndesiteAdvancements.ContraptionActors.AwardTo(this);
    }

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        Error = AssemblyException.Load(tag);
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        AssemblyException.Save(tag, Error);
        return base.ToClientTag(tag);
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Error = AssemblyException.Load(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        AssemblyException.Save(tag, Error);
        return base.Save(tag);
    }
}
