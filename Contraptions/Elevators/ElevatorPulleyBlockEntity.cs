using System;
using System.Collections.Generic;
using ArcCreate.Advancements;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Contraptions.Pulleys;
using ArcCreate.Kinetics;
using ArcCreate.Ponder.Levels;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;

namespace ArcCreate.Contraptions.Elevators;

public sealed class ElevatorPulleyBlockEntity : KineticBlockEntity, IAssembler, IContraptionController,
    IPosed
{
    private const string RunningTag = "Running";
    private const string OffsetTag = "Offset";
    private const string TargetTag = "ClientTarget";
    private const string ForcedTag = "ForceMovement";
    private const float SpeedPerBlock = 256.0f;
    private const float FastestMove = 1.99f;
    private const float SlowGain = 0.0075f;
    private const float FastGain = 0.0175f;
    private const float GainsPerTick = 3.0f;
    private const float ErrorDecay = 0.75f;
    private const float ArrivalDistance = 0.5f;
    private const float ArrivalVolume = 0.75f;
    private const float ArrivalPitch = 0.8f;
    private const float SoundRange = 16.0f;
    private const int SyncInterval = 3;
    private const int ReportInterval = 10;
    private const int LowestCell = 1;
    private const double ViewDistance = 384.0 * 384.0;

    private readonly PulleyGroup _group = new();
    private bool _startsNextTick;
    private bool _hasArrived = true;
    private bool _forcesPosition = true;
    private bool _isSynced;
    private float _offset;
    private float _offsetError;
    private float _movement;
    private int _target;
    private int _untilSync;
    private int _untilReport;

    float IPosed.Pose
    {
        get => _offset;
        set => _offset = value;
    }

    internal AssemblyException Error { get; private set; }
    AssemblyException IAssembler.Error => Error;
    internal bool IsRunning { get; private set; }
    internal bool ShowsCable => IsRunning || Level is SceneLevel;
    internal ControlledContraptionEntity Moved { get; private set; }

    private int Range => Math.Clamp(Pos.Y - LowestCell, 0, ContraptionSettings.LongestRope.Value);

    private ElevatorContraption Cabin => Moved?.Contraption as ElevatorContraption;

    private ControlledContraptionEntity Carried => _group.Leader is BlockPos leader
        ? (Level.GetBlockEntity(leader) as ElevatorPulleyBlockEntity)?.Moved
        : Moved;

    public override ulong GetType() => CreateElevators.PulleyType.GetGameType();

    public override double GetViewDistance() => ViewDistance;

    public override BlockEntity Clone()
    {
        var copy = new ElevatorPulleyBlockEntity();
        Clone(copy);
        return copy;
    }

    internal float GetOffset(float partialTicks)
    {
        return Carried is { Contraption: ElevatorContraption cabin } carried
            ? (float)(cabin.Anchor.Y - (carried.YOld + (carried.Y - carried.YOld) * partialTicks))
            : _offset;
    }

    internal void StartOrStop()
    {
        if (_group.Leader is BlockPos leader && Level.GetBlockEntity(leader) is ElevatorPulleyBlockEntity other)
            other.StartOrStop();
        else if (IsRunning)
            Disassemble();
        else
            _startsNextTick = true;
    }

    protected override void TickServer()
    {
        base.TickServer();
        if (IsRemoved())
            return;
        ForgetRemoved();
        if (_group.Leader != null)
            return;
        if (_startsNextTick)
        {
            _startsNextTick = false;
            Start();
            return;
        }

        if (!IsRunning || Cabin is not { } cabin)
            return;
        int target = FindTargetOffset(cabin);
        if (target != _target)
        {
            _target = target;
            RequestSync();
        }

        bool hadArrived = _hasArrived;
        Move();
        cabin.HasArrived = hadArrived;
        if (_hasArrived && !hadArrived)
        {
            Report(cabin);
            Level.PlaySound(null, Pos.Below((int)_offset), SoundEvents.IronTrapdoorClose, SoundSource.Blocks,
                ArrivalVolume, ArrivalPitch, SoundRange);
        }

        if (++_untilReport >= ReportInterval)
        {
            _untilReport = 0;
            if (_hasArrived && _target == GetNearestCell())
                Report(cabin);
            if (cabin.RefreshFloors(Level))
                ElevatorPackets.SendFloors(Moved, cabin);
        }

        if (_movement == 0.0f || ++_untilSync < SyncInterval)
            return;
        _untilSync = 0;
        MarkUnsaved();
        RequestSync();
    }

    protected override void TickClient()
    {
        ForgetRemoved();
        if (_group.Leader != null || !IsRunning || Cabin is not { } cabin)
            return;
        _offsetError *= ErrorDecay;
        cabin.HasArrived = _hasArrived;
        cabin.ShownTarget = Pos.Y - 1 - _target + cabin.ContactHeight;
        Move();
    }

    private void ForgetRemoved()
    {
        if (Moved is { Removed: true })
            Moved = null;
    }

    private int FindTargetOffset(ElevatorContraption cabin)
    {
        return cabin.FindTarget(Level) is int target ? Pos.Y - 1 - target + cabin.ContactHeight : GetNearestCell();
    }

    private void Move()
    {
        if (Moved.IsStalled)
        {
            _movement = 0.0f;
            Moved.Halt();
            return;
        }

        float left = _target - _offset;
        float fastest = Math.Min(Math.Abs(Speed) / SpeedPerBlock, FastestMove);
        float gain = SlowGain + (FastGain - SlowGain) * fastest;
        float slowest = MathF.Sqrt(2.0f * Math.Abs(left) * gain);
        float movement = Math.Clamp(left, -fastest, fastest);
        movement = Math.Clamp(movement, _movement - gain * GainsPerTick, _movement + gain * GainsPerTick);
        _movement = Math.Clamp(movement, -slowest, slowest);
        _hasArrived = Math.Abs(left) < ArrivalDistance;
        float before = _offset;
        _offset = Math.Clamp(_offset + _movement + _offsetError / 2.0f, 0.0f, Range);
        PutAtOffset();
        Moved.Yd = before - _offset;
    }

    private void PutAtOffset()
    {
        if (Cabin is not { } cabin)
            return;
        Vector3d top = Vector3d.CornerOf(cabin.Anchor);
        Moved.SetPos(top.X, top.Y - _offset, top.Z);
        Moved.Halt();
    }

    private void Report(ElevatorContraption cabin)
    {
        if (cabin.FindTarget(Level) is not int target)
            return;
        BlockPos contact = cabin.Column.At(target);
        if (Level.HasChunkAt(contact))
            ElevatorContactBlock.Reach(Level, contact);
    }

    private int GetNearestCell() => Math.Clamp((int)(_offset + 0.5f), 0, Range);

    private void Start()
    {
        RequestSync();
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

    private void Assemble()
    {
        int length = 0;
        while (length < Range && !IsBlocked(Pos.Below(length + 1)))
            length++;
        if (ElevatorContraption.Assemble(Level, Pos, length) is not { } cabin)
            return;
        IsRunning = true;
        _offset = length;
        _target = length;
        _movement = 0.0f;
        _hasArrived = true;
        _forcesPosition = true;
        StructureMover.Take(Level, cabin);
        Moved = new ControlledContraptionEntity(Level, Pos, cabin);
        PutAtOffset();
        Moved.ResetPrevious();
        Level.AddEntity(Moved);
        ContraptionSounds.PlayAssembled(Level, Pos);
        if (cabin.BreaksBlocks)
            AndesiteAdvancements.ContraptionActors.AwardTo(this);
        _group.Gather(Level, cabin, Pos, TryLead);
        ElevatorColumn column = ElevatorColumns.GetOrCreate(Level, cabin.Column);
        column.SetTarget(Pos.Y - 1 - length + cabin.ContactHeight);
        column.ConvertContacts();
        column.SetActive(true);
    }

    private bool IsBlocked(BlockPos pos)
    {
        BlockState state = Level.GetBlockState(pos);
        return !state.GetMaterial().IsReplaceable() && Collision.Exists(Level, pos);
    }

    private bool TryLead(BlockPos pos)
    {
        if (Level.GetBlockEntity(pos) is not ElevatorPulleyBlockEntity { IsRunning: false } other)
            return false;
        other._group.Leader = Pos;
        other.IsRunning = true;
        other.RequestSync();
        other.MarkUnsaved();
        return true;
    }

    private void StopFollowing()
    {
        _group.Leader = null;
        IsRunning = false;
        RequestSync();
        MarkUnsaved();
    }

    internal void Disassemble()
    {
        if (!IsRunning && Moved == null)
            return;
        IsRunning = false;
        List<BlockPos> followers = _group.Release();
        foreach (BlockPos pos in followers)
            if (Level.GetBlockEntity(pos) is ElevatorPulleyBlockEntity other && other._group.Leader == Pos)
                other.StopFollowing();
        if (Cabin is { } cabin)
        {
            ElevatorColumns.Find(Level, cabin.Column)?.SetActive(false);
            _offset = GetNearestCell();
            PutAtOffset();
        }

        Moved?.Disassemble();
        Moved = null;
        _offset = 0.0f;
        _movement = 0.0f;
        _forcesPosition = true;
        MarkUnsaved();
        RequestSync();
    }

    bool IContraptionController.IsAttachedTo(ControlledContraptionEntity entity) => Moved == entity;

    void IContraptionController.Attach(ControlledContraptionEntity entity)
    {
        if (entity.Contraption is not ElevatorContraption cabin)
            return;
        Moved = entity;
        if (Level.IsClientSide)
            return;
        IsRunning = true;
        ElevatorColumns.GetOrCreate(Level, cabin.Column).SetActive(true);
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
        _offset = tag.GetFloat(OffsetTag);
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
            _offsetError = offset - _offset;
            return;
        }

        _isSynced = true;
        _offset = offset;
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

    private void LoadState(CompoundTag tag)
    {
        IsRunning = tag.GetBoolean(RunningTag);
        _target = tag.GetInt(TargetTag);
        Error = AssemblyException.Load(tag);
        _group.Load(tag);
    }

    private void SaveState(CompoundTag tag)
    {
        tag.PutBoolean(RunningTag, IsRunning);
        tag.PutFloat(OffsetTag, _offset);
        tag.PutInt(TargetTag, _target);
        AssemblyException.Save(tag, Error);
        _group.Save(tag);
    }
}
