using System;
using System.Collections.Generic;
using ArcCreate.Advancements;
using ArcCreate.Arms.Points;
using ArcCreate.Equipment.Goggles.Info;
using ArcCreate.Kinetics;
using ArcCreate.Machines;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;

namespace ArcCreate.Arms;

public sealed class ArmBlockEntity : KineticBlockEntity
{
    private const string PointsTag = "InteractionPoints";
    private const string PhaseTag = "Phase";
    private const string PoweredTag = "Powered";
    private const string ItemTag = "HeldItem";
    private const string TargetTag = "TargetPointIndex";
    private const string ProgressTag = "MovementProgress";
    private const string OrderTag = "ScrollValue";
    private const int NoPoint = -1;
    private const int FastestSpeed = 256;
    private const float SpeedPerMove = 1024.0f;
    private const float Halfway = 0.5f;
    private const int ThinkInterval = 10;
    private const int RetryInterval = 5;
    private const float PickupVolume = 0.125f;
    private const float PickupPitch = 0.5f;
    private const float PickupSpread = 0.25f;
    private const float SoundRange = 16.0f;
    private const int ManyTargets = 10;

    private readonly Func<ItemInstance, int> _countRoom;
    private ArmPose _from = ArmPose.Resting;
    private float _fromBase;
    private float _progress;
    private int _target = NoPoint;
    private int _lastInput = NoPoint;
    private int _lastOutput = NoPoint;
    private int _untilThink;
    private int _untilRetry;
    private bool _isBlocked;
    private bool _isPowered;
    private bool _checkPower = true;

    public ArmBlockEntity()
    {
        _countRoom = CountRoom;
    }

    internal ArmPoints Points { get; } = new();
    internal ArmPhase Phase { get; private set; }
    internal ItemInstance Held { get; private set; } = ItemInstance.Empty;
    internal ArmOrder Order { get; private set; } = ArmOrder.First;
    internal bool IsOnCeiling => ArmBlock.IsOnCeiling(GetState());

    private float Step => Math.Min(FastestSpeed, Math.Abs(Speed)) / SpeedPerMove;

    private ArmPoint Target => GetPoint(Phase, _target);

    public override ulong GetType() => CreateMachines.ArmType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new ArmBlockEntity();
        Clone(copy);
        return copy;
    }

    internal void CheckPower() => _checkPower = true;

    internal void Assign(ListTag points)
    {
        Points.Assign(points);
        MarkChanged();
    }

    internal void Instruct(ArmPhase phase, ItemInstance held, int target)
    {
        Phase = phase;
        Held = held.Copy();
        _target = target;
        _progress = 0.0f;
    }

    internal void ChangeOrder()
    {
        Order = Order.Next;
        MarkChanged();
    }

    internal bool GiveItem(Player player)
    {
        if (Held.IsEmpty())
            return false;
        if (Level.IsClientSide)
            return true;
        MachineItems.Give(player, Level, Held);
        Held = ItemInstance.Empty;
        Phase = ArmPhase.SearchInputs;
        MarkChanged();
        return true;
    }

    internal void DropItem()
    {
        if (!Held.IsEmpty())
            Block.PopResource(Level, Pos, Held);
        Held = ItemInstance.Empty;
    }

    internal ArmPose GetPose(float partialTicks)
    {
        float progress = Math.Min(_progress + Step * partialTicks, 1.0f);
        ArmPoint point = Target;
        ArmPose target = point?.GetPose(Pos, IsOnCeiling) ?? ArmPose.Resting;
        float baseAngle = point == null ? _fromBase : ArmPose.Turn(_fromBase, target.Base, progress);
        return progress < Halfway
            ? ArmPose.Move(_from, ArmPose.Resting, baseAngle, progress / Halfway)
            : ArmPose.Move(ArmPose.Resting, target, baseAngle, (progress - Halfway) / Halfway);
    }

    protected override void TickClient()
    {
        Points.Resolve(Level, Pos);
        Move();
    }

    protected override void TickServer()
    {
        base.TickServer();
        if (IsRemoved())
            return;
        if (_checkPower)
            UpdatePower();
        if (Points.Resolve(Level, Pos))
        {
            MarkChanged();
            if (Points.Outputs.Count >= ManyTargets)
                BrassAdvancements.ArmManyTargets.AwardTo(this);
            if (Points.HasBurner)
                BrassAdvancements.ArmBurner.AwardTo(this);
        }

        bool wasMoving = _progress < 1.0f;
        Move();
        if (_progress >= 1.0f)
            Act();
        if (_untilThink-- > 0 && !(wasMoving && _progress >= 1.0f))
            return;
        _untilThink = ThinkInterval;
        if (_progress >= Halfway)
            Think();
    }

    private void Move()
    {
        _progress = Math.Min(_progress + Step, 1.0f);
        if (_progress < 1.0f && Phase == ArmPhase.MoveToInput)
            Target?.Hold();
    }

    private void UpdatePower()
    {
        _checkPower = false;
        bool isPowered = Level.HasNeighborSignal(Pos);
        if (isPowered == _isPowered)
            return;
        _isPowered = isPowered;
        MarkUnsaved();
    }

    private void Act()
    {
        switch (Phase)
        {
            case ArmPhase.MoveToInput:
                Collect();
                break;
            case ArmPhase.MoveToOutput:
                Deposit();
                break;
            case ArmPhase.SearchInputs:
            case ArmPhase.Dancing:
                if (_untilRetry > 0)
                    _untilRetry--;
                else if (!_isPowered)
                    FindInput();
                break;
        }
    }

    private void Think()
    {
        if (Phase is ArmPhase.SearchInputs or ArmPhase.Dancing)
        {
            ArmPhase wanted = Points.HasMusic ? ArmPhase.Dancing : ArmPhase.SearchInputs;
            if (wanted == Phase)
                return;
            Phase = wanted;
            MarkChanged();
        }
        else if (Phase == ArmPhase.SearchOutputs)
        {
            FindOutput();
        }
    }

    private void FindInput()
    {
        List<ArmPoint> inputs = Points.Inputs;
        int found = NoPoint;
        _isBlocked = false;
        int end = Order.GetEnd(_lastInput, inputs.Count);
        for (int i = Order.GetStart(_lastInput); i < end && found == NoPoint; i++)
            if (inputs[i].Refresh() && !inputs[i].Take(_countRoom, true).IsEmpty())
                found = i;
        _lastInput = Order.GetNextLast(_lastInput, found, inputs.Count);
        if (found != NoPoint)
            GoTo(ArmPhase.MoveToInput, found);
        else if (_isBlocked)
            _untilRetry = RetryInterval;
    }

    private void FindOutput()
    {
        List<ArmPoint> outputs = Points.Outputs;
        int found = NoPoint;
        int end = Order.GetEnd(_lastOutput, outputs.Count);
        for (int i = Order.GetStart(_lastOutput); i < end && found == NoPoint; i++)
            if (outputs[i].Refresh() && outputs[i].CountRoom(Held) > 0)
                found = i;
        _lastOutput = Order.GetNextLast(_lastOutput, found, outputs.Count);
        if (found != NoPoint)
            GoTo(ArmPhase.MoveToOutput, found);
    }

    private int CountRoom(ItemInstance stack)
    {
        ItemInstance left = stack.Copy();
        foreach (ArmPoint output in Points.Outputs)
        {
            if (output.Refresh())
                left.Shrink(output.CountRoom(left));
            if (left.IsEmpty())
                return stack.GetCount();
        }

        int room = stack.GetCount() - left.GetCount();
        _isBlocked |= room == 0;
        return room;
    }

    private void Collect()
    {
        ItemInstance taken = Target is { } point && point.Refresh()
            ? point.Take(_countRoom, false)
            : ItemInstance.Empty;
        if (taken.IsEmpty())
        {
            GoTo(ArmPhase.SearchInputs, NoPoint);
            return;
        }

        Held = taken;
        GoTo(ArmPhase.SearchOutputs, NoPoint);
        Level.PlaySound(null, Pos, SoundEvents.ItemPickup, SoundSource.Blocks, PickupVolume,
            PickupPitch + Level.Random.NextFloat() * PickupSpread, SoundRange);
    }

    private void Deposit()
    {
        if (Target is { } point && point.Refresh())
        {
            Held = point.Deposit(Held);
            if (Held.IsEmpty() && point is JukeboxPoint)
                BrassAdvancements.MusicalArm.AwardTo(this);
        }

        BrassAdvancements.MechanicalArm.AwardTo(this);
        if (Held.IsEmpty())
            Held = ItemInstance.Empty;
        GoTo(Held.IsEmpty() ? ArmPhase.SearchInputs : ArmPhase.SearchOutputs, NoPoint);
    }

    private void GoTo(ArmPhase phase, int target)
    {
        Phase = phase;
        _target = target;
        _progress = 0.0f;
        MarkChanged();
    }

    private ArmPoint GetPoint(ArmPhase phase, int index)
    {
        List<ArmPoint> points = phase == ArmPhase.MoveToInput ? Points.Inputs :
            phase == ArmPhase.MoveToOutput ? Points.Outputs : null;
        return points != null && index >= 0 && index < points.Count ? points[index] : null;
    }

    private void MarkChanged()
    {
        RequestSync();
        MarkUnsaved();
    }

    private void StartFrom(ArmPoint point)
    {
        _from = ArmPose.Resting;
        if (point != null)
        {
            _from = point.GetPose(Pos, IsOnCeiling);
            _fromBase = _from.Base;
        }

        Target?.Refresh();
    }

    private protected override void AddHoverInfo(InfoText text, bool isSneaking)
    {
        base.AddHoverInfo(text, isSneaking);
        if (text.IsSectionEmpty && !isSneaking && Points is { IsAssigned: true, Count: 0 })
            text.AddHint("create.hint.mechanical_arm_no_targets");
    }

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        ArmPhase phase = Phase;
        int target = _target;
        ReadState(tag);
        ListTag points = tag.GetList(PointsTag, Tag.TagCompound);
        if (!Points.IsAssigned || points.Size() != Points.Count)
            Points.Assign(points);
        if (Level != null && (phase != Phase || target != _target))
            StartFrom(GetPoint(phase, target));
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        base.ToClientTag(tag);
        WriteState(tag);
        tag.Put(PointsTag, Points.Save(Pos));
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        ReadState(tag);
        _isPowered = tag.GetBoolean(PoweredTag);
        if (tag.Contains(PointsTag))
            Points.Assign(tag.GetList(PointsTag, Tag.TagCompound));
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        WriteState(tag);
        tag.PutBoolean(PoweredTag, _isPowered);
        if (Points.IsAssigned)
            tag.Put(PointsTag, Points.Save(Pos));
        return tag;
    }

    private void ReadState(CompoundTag tag)
    {
        Held = tag.Contains(ItemTag) ? new ItemInstance(tag.GetCompound(ItemTag)) : ItemInstance.Empty;
        Phase = (ArmPhase)tag.GetByte(PhaseTag);
        Order = ArmOrder.Get(tag.GetByte(OrderTag));
        _target = tag.GetInt(TargetTag);
        _progress = tag.GetFloat(ProgressTag);
    }

    private void WriteState(CompoundTag tag)
    {
        if (!Held.IsEmpty())
            tag.Put(ItemTag, Held.Save(new CompoundTag()));
        tag.PutByte(PhaseTag, (byte)Phase);
        tag.PutByte(OrderTag, (byte)Order.Id);
        tag.PutInt(TargetTag, _target);
        tag.PutFloat(ProgressTag, _progress);
    }
}
