using System;
using System.Collections.Generic;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Schedules.Conditions;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Schedules;

internal sealed class ScheduleRunner
{
    internal const int Unknown = -1;
    private const string CurrentTag = "CurrentEntry";
    private const string AutomaticTag = "AutoSchedule";
    private const string PausedTag = "Paused";
    private const string FinishedTag = "Completed";
    private const string ScheduleTag = "Schedule";
    private const string PhaseTag = "State";
    private const string TitleTag = "Title";
    private const string PassedTag = "ConditionProgress";
    private const string ProgressTag = "ConditionContext";
    private const string TripsTag = "TransitTimes";
    private const int RestTicks = 40;

    private readonly Train _train;
    private int[] _passed = Array.Empty<int>();
    private CompoundTag[] _progress = Array.Empty<CompoundTag>();
    private int[] _trips = Array.Empty<int>();
    private int _tripTicks;
    private int _rest;

    internal ScheduleRunner(Train train)
    {
        _train = train;
    }

    internal Schedule Schedule { get; private set; }
    internal bool IsPaused { get; private set; } = true;
    internal bool IsFinished { get; private set; }
    internal bool IsAutomatic { get; private set; }
    internal int Current { get; private set; }
    internal SchedulePhase Phase { get; private set; }
    internal string Title { get; set; } = string.Empty;
    internal CargoWatch Cargo { get; } = new();
    internal IReadOnlyList<int> Trips => _trips;
    private ScheduleStep Step => Schedule.Steps[Current];

    internal void Tick()
    {
        if (Schedule == null || IsPaused || _train.IsDerailed)
            return;
        if (_train.Navigation.Destination != null)
        {
            _tripTicks++;
            return;
        }

        if (ReachesEnd())
            return;
        if (_rest > 0)
            _rest--;
        else if (Phase == SchedulePhase.Waiting)
            Wait();
        else if (Phase == SchedulePhase.Preparing)
            Depart();
    }

    internal Route StartStep() => Schedule == null || IsPaused || ReachesEnd() ? null : Step.Instruction.Start(_train);

    internal void Continue()
    {
        Phase = SchedulePhase.Preparing;
        Current++;
    }

    internal void Rest() => _rest = RestTicks;

    internal bool FindDriver()
    {
        if (_train.HasFrontDriver || _train.HasBackDriver)
            return true;
        _train.Status.MissDriver(false);
        Rest();
        return false;
    }

    internal void Arrive()
    {
        if (Schedule == null || Phase != SchedulePhase.Travelling)
            return;
        Phase = SchedulePhase.Waiting;
        Cargo.Start(_train);
        if (Current >= Schedule.Steps.Count)
            return;
        if (_tripTicks > 0)
            _trips[Current] = _trips[Current] > 0 ? (_trips[Current] + _tripTicks) / 2 : _tripTicks;
        _passed = new int[Step.Waits.Count];
        _progress = new CompoundTag[Step.Waits.Count];
        for (int i = 0; i < _progress.Length; i++)
            _progress[i] = new CompoundTag();
    }

    internal void Interrupt()
    {
        if (Schedule == null || Phase != SchedulePhase.Travelling)
            return;
        Phase = SchedulePhase.Preparing;
        _rest = 0;
    }

    internal void Pause()
    {
        if (Schedule != null && !IsPaused)
            _train.Status.PauseForDriver();
        IsPaused = true;
    }

    internal void Resume() => IsPaused = false;

    internal void Follow(Schedule schedule, bool isAutomatic)
    {
        Reset();
        Schedule = schedule;
        IsAutomatic = isAutomatic;
        IsPaused = false;
        Current = schedule.Progress;
        ForgetTrips();
        _train.Status.ForgetScheduleProblems();
        _train.ShowSchedule(true);
    }

    internal ItemInstance GiveBack()
    {
        ItemInstance item = ItemInstance.Empty;
        if (Schedule != null && !IsAutomatic)
        {
            Schedule.Progress = Current;
            item = new ItemInstance(CreateSchedules.Item);
            ScheduleItem.Write(item, Schedule);
        }

        _train.Navigation.Cancel();
        Reset();
        _train.ShowSchedule(false);
        return item;
    }

    internal string DescribeWait()
    {
        if (Phase != SchedulePhase.Waiting || Current >= Schedule.Steps.Count || _passed.Length == 0)
            return string.Empty;
        List<WaitCondition> wait = Step.Waits[0];
        return _passed[0] < wait.Count ? wait[_passed[0]].DescribeWait(_train, _progress[0]) : string.Empty;
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        if (Schedule == null)
            return tag;
        tag.Put(ScheduleTag, Schedule.Save());
        tag.PutInt(CurrentTag, Current);
        tag.PutBoolean(AutomaticTag, IsAutomatic);
        tag.PutBoolean(PausedTag, IsPaused);
        tag.PutBoolean(FinishedTag, IsFinished);
        tag.PutInt(PhaseTag, (int)Phase);
        tag.PutString(TitleTag, Title);
        tag.PutIntArray(PassedTag, _passed);
        tag.PutIntArray(TripsTag, _trips);
        var progress = new ListTag();
        foreach (CompoundTag condition in _progress)
            progress.Add(condition);
        tag.Put(ProgressTag, progress);
        return tag;
    }

    internal void Load(CompoundTag tag)
    {
        if (!tag.Contains(ScheduleTag))
            return;
        Schedule = Schedule.Load(tag.GetCompound(ScheduleTag));
        Current = Math.Max(0, tag.GetInt(CurrentTag));
        IsAutomatic = tag.GetBoolean(AutomaticTag);
        IsPaused = tag.GetBoolean(PausedTag);
        IsFinished = tag.GetBoolean(FinishedTag);
        Phase = (SchedulePhase)Math.Clamp(tag.GetInt(PhaseTag), 0, (int)SchedulePhase.Waiting);
        Title = tag.GetString(TitleTag);
        _trips = tag.GetIntArray(TripsTag);
        if (_trips.Length != Schedule.Steps.Count)
            ForgetTrips();
        _passed = tag.GetIntArray(PassedTag);
        ListTag progress = tag.GetList(ProgressTag, Tag.TagCompound);
        _progress = new CompoundTag[progress.Size()];
        for (int i = 0; i < _progress.Length; i++)
            _progress[i] = progress.GetCompound(i);
        if (Phase == SchedulePhase.Waiting && !FitsStep())
            Phase = SchedulePhase.Preparing;
    }

    private bool FitsStep()
    {
        return Current < Schedule.Steps.Count && _passed.Length == Step.Waits.Count &&
               _progress.Length == _passed.Length;
    }

    private void Depart()
    {
        if (StartStep() is not { } route)
            return;
        _train.Status.FindPath();
        if (route.Destination == _train.Station)
        {
            Phase = SchedulePhase.Travelling;
            _tripTicks = 0;
            Arrive();
        }
        else if (_train.Navigation.Start(route))
        {
            Phase = SchedulePhase.Travelling;
            _tripTicks = 0;
        }
    }

    private void Wait()
    {
        if (!Step.Instruction.HasWait)
        {
            Continue();
            return;
        }

        Cargo.Tick(_train);
        for (int i = 0; i < _passed.Length; i++)
        {
            List<WaitCondition> wait = Step.Waits[i];
            if (_passed[i] < wait.Count && wait[_passed[i]].IsMet(_train, _progress[i]))
            {
                _passed[i]++;
                _progress[i] = new CompoundTag();
            }

            if (_passed[i] < wait.Count)
                continue;
            Continue();
            return;
        }
    }

    private bool ReachesEnd()
    {
        if (Current < Schedule.Steps.Count)
            return false;
        Current = 0;
        if (Schedule.IsCyclic)
            return true;
        IsPaused = true;
        IsFinished = true;
        return true;
    }

    private void ForgetTrips()
    {
        _trips = new int[Schedule.Steps.Count];
        Array.Fill(_trips, Unknown);
    }

    private void Reset()
    {
        Schedule = null;
        IsPaused = true;
        IsFinished = false;
        IsAutomatic = false;
        Current = 0;
        Phase = SchedulePhase.Preparing;
        Title = string.Empty;
        _passed = Array.Empty<int>();
        _progress = Array.Empty<CompoundTag>();
        _trips = Array.Empty<int>();
        _tripTicks = 0;
        _rest = 0;
    }
}
