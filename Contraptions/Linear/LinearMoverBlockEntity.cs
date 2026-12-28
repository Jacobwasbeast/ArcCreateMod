using System;
using ArcCreate.Advancements;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Kinetics;
using ArcCreate.Logistics.Filters;
using ArcCreate.Ponder.Levels;
using ArcCreate.Settings;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Linear;

public abstract class LinearMoverBlockEntity : KineticBlockEntity, IAssembler, IContraptionController,
    INumbered, IPosed
{
    private const string RunningTag = "Running";
    private const string WaitingTag = "Waiting";
    private const string OffsetTag = "Offset";
    private const string ForcedTag = "ForceMovement";
    private const float SpeedPerBlock = 512.0f;
    private const float FastestMove = 0.49f;
    private const float ErrorDecay = 0.75f;
    private const float PixelsPerBlock = 16.0f;
    private const int SyncInterval = 3;
    private const int IconRow = 1;

    private static readonly NumberRange s_modes = new("create.contraptions.movement_mode",
        new NumberOption("create.contraptions.movement_mode.move_place", 9, IconRow),
        new NumberOption("create.contraptions.movement_mode.move_place_returned", 10, IconRow),
        new NumberOption("create.contraptions.movement_mode.move_never_place", 11, IconRow));

    private readonly NumberSetting _mode = new(s_modes, 0);
    private readonly TurnLimit _limit = new();
    private bool _assembleNextTick;
    private bool _isWaiting;
    private bool _forcesPosition = true;
    private bool _isSynced;
    private float _offsetError;
    private int _untilSync;

    float IPosed.Pose
    {
        get => Offset;
        set => Offset = value;
    }

    internal AssemblyException Error { get; private set; }
    AssemblyException IAssembler.Error => Error;
    internal bool IsRunning { get; private set; }
    internal bool ShowsCable => IsRunning || Level is SceneLevel;
    internal ControlledContraptionEntity Moved { get; private set; }
    protected float Offset { get; private set; }
    protected bool IsWaiting => _isWaiting;
    protected abstract int Range { get; }
    protected abstract int StartOffset { get; }
    protected abstract Direction Outward { get; }
    protected virtual bool NeedsContraption => true;
    protected virtual bool IsPassive => false;
    protected virtual float DirectedSpeed => Speed;
    private float Movement => Math.Clamp(BasicMovement + _offsetError / 2.0f, -Offset, Range - Offset);
    protected float BasicMovement => _limit.Clamp(Math.Clamp(DirectedSpeed / SpeedPerBlock, -FastestMove, FastestMove));

    NumberSetting INumbered.Number => _mode;

    bool INumbered.NeedsWrench => false;

    protected abstract bool Assemble();

    private protected abstract FilterSlot? FindModeSlot(Direction side);

    FilterSlot? INumbered.FindNumberSlot(Direction side) => FindModeSlot(side);

    void INumbered.OnNumberChanged() => _isWaiting = false;

    internal void StartOrStop() => _assembleNextTick = true;

    internal void ForgetError()
    {
        if (Error == null)
            return;
        Error = null;
        RequestSync();
    }

    internal virtual float GetOffset(float partialTicks)
    {
        return Math.Clamp(Offset + (partialTicks - 0.5f) * (IsRunning && !_isWaiting ? Movement : 0.0f), 0.0f, Range);
    }

    protected void CopyMode(LinearMoverBlockEntity copy) => copy._mode.Set(_mode.Value);

    protected override void TickServer()
    {
        base.TickServer();
        if (IsRemoved())
            return;
        ForgetRemoved();
        if (IsPassive)
            return;
        if (Moved != null && ++_untilSync >= SyncInterval)
        {
            _untilSync = 0;
            RequestSync();
        }

        if (_isWaiting)
        {
            Moved?.Halt();
            return;
        }

        if (_assembleNextTick)
        {
            _assembleNextTick = false;
            FollowRotation();
            return;
        }

        Advance();
    }

    protected override void TickClient()
    {
        ForgetRemoved();
        if (IsPassive)
            return;
        _offsetError *= ErrorDecay;
        if (!_isWaiting)
        {
            Advance();
            return;
        }

        if (Moved == null)
            return;
        Offset += _offsetError / 2.0f;
        PutAtOffset();
    }

    private void ForgetRemoved()
    {
        if (Moved is { Removed: true })
            Moved = null;
    }

    private void FollowRotation()
    {
        RequestSync();
        if (IsRunning)
        {
            if (Speed == 0.0f)
                PlaceOrWait();
            return;
        }

        if (Speed == 0.0f)
            return;
        try
        {
            Assemble();
            Error = null;
        }
        catch (AssemblyException error)
        {
            Error = error;
        }
    }

    protected void StartAt(float offset)
    {
        IsRunning = true;
        Offset = offset;
        _offsetError = 0.0f;
        _forcesPosition = true;
        RequestSync();
    }

    private protected void Carry(TranslatingContraption contraption)
    {
        StructureMover.Take(Level, contraption);
        Moved = new ControlledContraptionEntity(Level, Pos, contraption);
        PutAtOffset();
        Moved.ResetPrevious();
        _forcesPosition = true;
        Level.AddEntity(Moved);
        ContraptionSounds.PlayAssembled(Level, Pos);
        if (contraption.BreaksBlocks)
            AndesiteAdvancements.ContraptionActors.AwardTo(this);
    }

    private void Advance()
    {
        if (!IsRunning || Moved == null && NeedsContraption)
            return;
        float movement = Movement;
        float next = Offset + movement;
        if (_limit.Use(BasicMovement))
        {
            _forcesPosition = true;
            RequestSync();
        }

        if ((int)next != (int)Offset)
            OnCellChanged();
        if (!IsRunning)
            return;
        if (Moved is { IsStalled: true })
        {
            Moved.Halt();
        }
        else if (IsBlocked(movement, next))
        {
            Offset = GetNearestCell(Offset);
            PutAtOffset();
            Moved.Halt();
            OnBlocked();
            return;
        }
        else
        {
            Offset = next;
        }

        if (Offset > 0.0f && Offset < Range)
            return;
        Offset = Math.Clamp(Offset, 0.0f, Range);
        if (Level.IsClientSide)
            return;
        PutAtOffset();
        PlaceOrWait();
        if (!_isWaiting)
            return;
        _forcesPosition = true;
        RequestSync();
    }

    private bool IsBlocked(float movement, float next)
    {
        if (Moved?.Contraption is not TranslatingContraption contraption || movement == 0.0f)
            return false;
        Vector3d step = Vector3d.StepOf(Outward) * movement;
        Moved.Xd = step.X;
        Moved.Yd = step.Y;
        Moved.Zd = step.Z;
        Place(contraption, next);
        return PathCheck.IsBlocked(Moved, contraption, movement > 0.0f ? Outward : Outward.GetOpposite());
    }

    protected virtual void OnCellChanged()
    {
    }

    protected virtual void OnBlocked()
    {
        if (Level.IsClientSide)
        {
            _isWaiting = true;
            return;
        }

        Offset = GetNearestCell(Offset - Movement);
        PutAtOffset();
        PlaceOrWait();
    }

    private int GetNearestCell(float offset) => Math.Clamp((int)(offset + 0.5f), 0, Range);

    private void PlaceOrWait()
    {
        var mode = (MovementMode)_mode.Value;
        if (mode == MovementMode.NeverPlace ||
            mode == MovementMode.PlaceReturned && (int)(Offset + 0.5f) != StartOffset)
            _isWaiting = true;
        else
            Disassemble();
    }

    internal void Disassemble()
    {
        if (!IsRunning && Moved == null)
            return;
        BeforePlacing();
        if (Moved != null)
        {
            PutAtOffset();
            Moved.Disassemble();
        }

        IsRunning = false;
        Moved = null;
        RequestSync();
    }

    protected void SnapToCell() => Offset = GetNearestCell(Offset);

    protected virtual void BeforePlacing()
    {
    }

    internal void OnLineBroken()
    {
        Offset = 0.0f;
        RequestSync();
    }

    private void PutAtOffset()
    {
        if (Moved is not { Removed: false, Contraption: TranslatingContraption contraption })
            return;
        Place(contraption, Offset);
        if (Speed == 0.0f || _isWaiting)
            Moved.Halt();
    }

    private void Place(TranslatingContraption contraption, float offset)
    {
        Vector3d position = Vector3d.CornerOf(contraption.Anchor) + Vector3d.StepOf(Outward) * offset;
        Moved.SetPos(position.X, position.Y, position.Z);
    }

    protected override void OnSpeedChanged(float before)
    {
        base.OnSpeedChanged(before);
        _limit.Follow(this, TurnUnit.Blocks);
        if (IsPassive)
            return;
        _assembleNextTick = true;
        _isWaiting = false;
        if (Moved?.Contraption == null || before == 0.0f || Math.Sign(before) == Math.Sign(Speed))
            return;
        if (!Moved.IsStalled)
        {
            Offset = MathF.Round(Offset * PixelsPerBlock) / PixelsPerBlock;
            PutAtOffset();
        }

        Moved.Contraption.StopActors();
    }

    bool IContraptionController.IsAttachedTo(ControlledContraptionEntity entity) => Moved == entity;

    void IContraptionController.Attach(ControlledContraptionEntity entity)
    {
        if (entity.Contraption is not TranslatingContraption)
            return;
        Moved = entity;
        if (Level.IsClientSide)
            return;
        IsRunning = true;
        MarkUnsaved();
        RequestSync();
    }

    void IContraptionController.OnStalled()
    {
        _forcesPosition = true;
        RequestSync();
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        LoadState(tag);
        Offset = tag.GetFloat(OffsetTag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        SaveState(tag);
        return tag;
    }

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        LoadState(tag);
        float offset = tag.GetFloat(OffsetTag);
        if (IsRunning && _isSynced && !tag.GetBoolean(ForcedTag))
        {
            _offsetError = offset - Offset;
            return;
        }

        _isSynced = true;
        Offset = offset;
        _offsetError = 0.0f;
        if (IsRunning)
            PutAtOffset();
        else
            Moved = null;
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        base.ToClientTag(tag);
        SaveState(tag);
        tag.PutBoolean(ForcedTag, _forcesPosition);
        _forcesPosition = false;
        return tag;
    }

    protected virtual void LoadState(CompoundTag tag)
    {
        IsRunning = tag.GetBoolean(RunningTag);
        _isWaiting = tag.GetBoolean(WaitingTag);
        Error = AssemblyException.Load(tag);
        _mode.Load(tag);
        _limit.Load(tag);
    }

    protected virtual void SaveState(CompoundTag tag)
    {
        tag.PutBoolean(RunningTag, IsRunning);
        tag.PutBoolean(WaitingTag, _isWaiting);
        tag.PutFloat(OffsetTag, Offset);
        AssemblyException.Save(tag, Error);
        _mode.Save(tag);
        _limit.Save(tag);
    }
}
