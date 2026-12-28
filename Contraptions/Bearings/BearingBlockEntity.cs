using System;
using ArcCreate.Advancements;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Equipment.Goggles.Info;
using ArcCreate.Kinetics;
using ArcCreate.Logistics.Filters;
using ArcCreate.Settings;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Bearings;

public abstract class BearingBlockEntity : GeneratorBlockEntity, IAssembler, IBearing, IContraptionController,
    IMovedBlockEntity, INumbered, IPosed
{
    private const string RunningTag = "Running";
    private const string AngleTag = "Angle";
    private const float DegreesPerTick = 0.3f;
    private const float FullTurn = 360.0f;
    private const float ReturnedAngle = 22.5f;
    private const int SyncInterval = 3;

    private readonly NumberSetting _choice;
    private readonly TurnLimit _limit = new();
    private float _angle;
    private float _angleError;
    private int _untilSync;

    private protected BearingBlockEntity(NumberRange choices)
    {
        _choice = new NumberSetting(choices, 0);
    }

    NumberSetting INumbered.Number => _choice;

    bool INumbered.NeedsWrench => false;

    float IPosed.Pose
    {
        get => _angle;
        set => _angle = value;
    }

    internal AssemblyException Error { get; private set; }
    AssemblyException IAssembler.Error => Error;
    public bool IsRunning { get; private set; }
    internal ControlledContraptionEntity Moved { get; private set; }
    protected bool AssembleNextTick { get; set; }
    protected int Choice => _choice.Value;
    protected virtual float TurningSpeed => Speed;
    protected virtual int FewestSails => 0;
    protected virtual bool NeedsRotation => true;
    private Direction Facing => FacingKineticBlock.FacingOf(GetState());
    private bool HasNeighbour => !Level.GetBlockState(Pos.Relative(Facing)).GetMaterial().IsReplaceable();
    private float DegreesNow => Speed == 0.0f ? 0.0f : _limit.Clamp(TurningSpeed * DegreesPerTick);
    private bool IsReturned => System.Math.Abs(_angle) is < ReturnedAngle or > FullTurn - ReturnedAngle;

    protected abstract bool PlacesWhenStopped(bool isReturned);

    public void Toggle()
    {
        if (IsRunning)
            Disassemble();
        else
            AssembleNextTick = true;
    }

    public float GetAngle(float partialTicks)
    {
        return Moved == null || Moved.IsStalled || !IsRunning
            ? _angle
            : _angle + (DegreesNow + _angleError / SyncInterval) * partialTicks;
    }

    FilterSlot? INumbered.FindNumberSlot(Direction side) => FacingSlots.Find(side, Facing);

    void INumbered.OnNumberChanged() => OnChoiceChanged();

    protected virtual void OnChoiceChanged()
    {
    }

    protected void CopyChoice(BearingBlockEntity copy) => copy._choice.Set(_choice.Value);

    protected override void TickServer()
    {
        base.TickServer();
        if (IsRemoved())
            return;
        if (AssembleNextTick)
        {
            AssembleNextTick = false;
            if (!FollowRotation())
                return;
        }

        if (Moved != null && ++_untilSync >= SyncInterval)
        {
            _untilSync = 0;
            RequestSync();
        }

        Turn(DegreesNow);
    }

    protected override void TickClient()
    {
        _angleError /= 2.0f;
        Turn(DegreesNow + _angleError / SyncInterval);
    }

    private bool FollowRotation()
    {
        if (!IsRunning)
        {
            if (Speed != 0.0f || !NeedsRotation)
                Assemble();
            return true;
        }

        if (Speed != 0.0f || Moved != null && Moved.Contraption.Blocks.Count > 0 && !PlacesWhenStopped(IsReturned))
            return true;
        Disassemble();
        return false;
    }

    private void Turn(float degrees)
    {
        if (!IsRunning)
            return;
        if (Moved is not { IsStalled: true })
        {
            _angle = (_angle + degrees) % FullTurn;
            _limit.Use(DegreesNow);
        }

        ApplyAngle();
    }

    private void ApplyAngle()
    {
        if (Moved != null)
            Moved.Angle = _angle;
    }

    private void Assemble()
    {
        BearingContraption contraption;
        try
        {
            contraption = BearingContraption.Assemble(Level, Pos, Facing, FewestSails);
        }
        catch (AssemblyException error)
        {
            Error = error;
            RequestSync();
            return;
        }

        if (contraption == null)
            return;
        Error = null;
        StructureMover.Take(Level, contraption);
        BlockPos anchor = Pos.Relative(Facing);
        Moved = new ControlledContraptionEntity(Level, Pos, contraption) { Axis = Facing.Axis };
        Moved.SetPos(anchor.X, anchor.Y, anchor.Z);
        Level.AddEntity(Moved);
        ContraptionSounds.PlayAssembled(Level, Pos);
        IsRunning = true;
        _angle = 0.0f;
        RequestSync();
        UpdateGeneratedSpeed();
        OnAssembled(contraption);
    }

    private protected virtual void OnAssembled(BearingContraption contraption)
    {
        if (contraption.BreaksBlocks)
            AndesiteAdvancements.ContraptionActors.AwardTo(this);
    }

    public virtual void Disassemble()
    {
        if (!IsRunning && Moved == null)
            return;
        _angle = 0.0f;
        _limit.Clear();
        if (!NeedsRotation)
            ApplyAngle();
        Moved?.Disassemble();
        Moved = null;
        IsRunning = false;
        UpdateGeneratedSpeed();
        AssembleNextTick = false;
        RequestSync();
    }

    protected override void OnSpeedChanged(float before)
    {
        base.OnSpeedChanged(before);
        AssembleNextTick = true;
        if (NeedsRotation)
            _limit.Follow(this, TurnUnit.Degrees);
        if (Moved?.Contraption == null || before == 0.0f || System.Math.Sign(before) == System.Math.Sign(Speed))
            return;
        if (!Moved.IsStalled)
        {
            _angle = MathF.Round(_angle);
            ApplyAngle();
        }

        Moved.Contraption.StopActors();
    }

    bool IContraptionController.IsAttachedTo(ControlledContraptionEntity entity) => Moved == entity;

    void IContraptionController.Attach(ControlledContraptionEntity entity)
    {
        if (entity.Contraption is not BearingContraption || GetState().GetBlock() is not BearingBlock)
            return;
        Moved = entity;
        Moved.Axis = Facing.Axis;
        BlockPos anchor = Pos.Relative(Facing);
        entity.SetPos(anchor.X, anchor.Y, anchor.Z);
        if (Level.IsClientSide)
            return;
        IsRunning = true;
        MarkUnsaved();
        RequestSync();
    }

    void IContraptionController.OnStalled() => RequestSync();

    void IMovedBlockEntity.OnPlacedByContraption(StructureTransform transform)
    {
        IsRunning = false;
        _angle = 0.0f;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        LoadState(tag);
        _angle = tag.GetFloat(AngleTag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        SaveState(tag);
        return tag;
    }

    private protected override void AddHoverInfo(InfoText text, bool isSneaking)
    {
        base.AddHoverInfo(text, isSneaking);
        if (text.IsSectionEmpty && !isSneaking && !IsRunning &&
            (Speed != 0.0f || !NeedsRotation) && HasNeighbour)
            text.AddHint("create.hint.empty_bearing");
    }

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        LoadState(tag);
        float angle = tag.GetFloat(AngleTag);
        if (!IsRunning)
            Moved = null;
        if (IsRunning && Moved is { IsStalled: false })
            _angleError = Angles.Shortest(_angle, angle);
        else
            _angle = angle;
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        base.ToClientTag(tag);
        SaveState(tag);
        return tag;
    }

    private void LoadState(CompoundTag tag)
    {
        IsRunning = tag.GetBoolean(RunningTag);
        Error = AssemblyException.Load(tag);
        _choice.Load(tag);
        _limit.Load(tag);
    }

    private void SaveState(CompoundTag tag)
    {
        tag.PutBoolean(RunningTag, IsRunning);
        tag.PutFloat(AngleTag, _angle);
        AssemblyException.Save(tag, Error);
        _choice.Save(tag);
        _limit.Save(tag);
    }
}
