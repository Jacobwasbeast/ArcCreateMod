using System;
using ArcCreate.Kinetics;
using ArcCreate.Relays;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Sequencing;

public sealed class SequencedGearshiftBlockEntity : KineticBlockEntity
{
    private const string StepTag = "InstructionIndex";
    private const string DurationTag = "InstructionDuration";
    private const string ProgressTag = "InstructionProgress";
    private const string TimerTag = "Timer";
    private const string PoweredTag = "PrevPowered";
    private const int Idle = -1;

    private int _step = Idle;
    private int _duration = Idle;
    private float _progress;
    private int _timer;
    private bool _wasPowered;

    internal Sequence Sequence { get; private set; } = new();

    protected override bool SetsTurnGoal => true;

    private int Factor => Sequence.Get(_step)?.Factor ?? 0;

    public override ulong GetType() => CreateRotation.SequencerType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new SequencedGearshiftBlockEntity { Sequence = new Sequence(Sequence) };
        Clone(copy);
        return copy;
    }

    internal override float GetShaftRatio(Direction side)
    {
        return Source is BlockPos source && AxisMath.Straight(source - Pos) != side ? Factor : 1.0f;
    }

    internal void Configure(Sequence sequence)
    {
        Run(Idle);
        Sequence = sequence;
        RequestSync();
        MarkUnsaved();
    }

    internal void OnSignal(bool isPowered, bool isRunning)
    {
        bool isRising = isPowered && !_wasPowered;
        _wasPowered = isPowered;
        if (isRising && Sequence.Get(_step)?.Type == InstructionType.Await)
            Run(_step + 1);
        if (_step != Idle || isPowered == isRunning)
            return;
        if (!isPowered)
            ShowStep(0);
        else if (Speed != 0.0f)
            Run(0);
    }

    protected override void TickServer()
    {
        base.TickServer();
        if (IsRemoved() || _step == Idle || _duration < 0)
            return;
        if (_timer >= _duration)
        {
            Run(_step + 1);
            return;
        }

        _timer++;
        _progress += Sequence.Get(_step).Type.GetProgress(TheoreticalSpeed);
    }

    protected override void OnSpeedChanged(float before)
    {
        base.OnSpeedChanged(before);
        if (_step == Idle || Math.Abs(before) == Math.Abs(TheoreticalSpeed))
            return;
        if (Speed == 0.0f)
        {
            Run(Idle);
            return;
        }

        _duration = Sequence.Get(_step).GetDuration(_progress, TheoreticalSpeed);
        _timer = 0;
    }

    private void Run(int index)
    {
        Instruction step = Sequence.Get(index);
        DetachNeighbours();
        _progress = 0.0f;
        _timer = 0;
        if (step == null || step.Type == InstructionType.End)
        {
            _step = Idle;
            _duration = Idle;
            TurnGoal = null;
            RequestSync();
            if (!Level.HasNeighborSignal(Pos))
                ShowStep(0);
            return;
        }

        _step = index;
        _duration = step.GetDuration(0.0f, TheoreticalSpeed);
        TurnGoal = step.Type.Measure is { } unit
            ? TurnTarget.At(unit, step.Value, TheoreticalSpeed * step.Factor)
            : null;
        RequestSync();
        ShowStep(index + 1);
    }

    private void ShowStep(int step) => Switch(SequencedGearshiftBlock.WithStep(GetState(), step), Block.UpdateAll);

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        _step = tag.GetInt(StepTag);
        Sequence.Load(tag);
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        base.ToClientTag(tag);
        tag.PutInt(StepTag, _step);
        Sequence.Save(tag);
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        _step = tag.GetInt(StepTag);
        _duration = tag.GetInt(DurationTag);
        _progress = tag.GetFloat(ProgressTag);
        _timer = tag.GetInt(TimerTag);
        _wasPowered = tag.GetBoolean(PoweredTag);
        Sequence.Load(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        tag.PutInt(StepTag, _step);
        tag.PutInt(DurationTag, _duration);
        tag.PutFloat(ProgressTag, _progress);
        tag.PutInt(TimerTag, _timer);
        tag.PutBoolean(PoweredTag, _wasPowered);
        Sequence.Save(tag);
        return tag;
    }
}
