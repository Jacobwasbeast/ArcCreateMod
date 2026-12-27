using System.Collections.Generic;
using ArcCreate.Trains.Schedules;
using ArcCreate.Trains.Schedules.Conditions;
using ArcCreate.Trains.Schedules.Instructions;

namespace ArcCreate.Screens.Schedules;

internal sealed class ScheduleDraft
{
    internal ScheduleDraft(Schedule schedule)
    {
        Schedule = schedule;
    }

    internal Schedule Schedule { get; }
    internal int Edits { get; private set; }
    internal PartPlace? Edited { get; private set; }

    internal SchedulePart Get(PartPlace place)
    {
        ScheduleStep step = Schedule.Steps[place.Step];
        return place.IsStep ? step.Instruction : step.Waits[place.Wait][place.Condition];
    }

    internal static PartCatalog GetCatalog(PartPlace place)
    {
        return place.IsStep ? ScheduleParts.Instructions : ScheduleParts.Conditions;
    }

    internal bool CanRemove(PartPlace place)
    {
        if (place.IsStep)
            return true;
        List<List<WaitCondition>> waits = Schedule.Steps[place.Step].Waits;
        return waits.Count > 1 || waits[0].Count > 1;
    }

    internal void NoteEdit() => Edits++;

    internal void Select(PartPlace? place)
    {
        Edited = place;
        Edits++;
    }

    internal void Replace(PartPlace place, SchedulePart part)
    {
        ScheduleStep step = Schedule.Steps[place.Step];
        if (place.IsStep)
        {
            step.Instruction = (Instruction)part;
            step.PrepareWaits();
        }
        else
        {
            step.Waits[place.Wait][place.Condition] = (WaitCondition)part;
        }

        NoteEdit();
    }

    internal PartPlace AddStep()
    {
        var step = new ScheduleStep(new TravelInstruction());
        step.PrepareWaits();
        Schedule.Steps.Add(step);
        NoteEdit();
        return new PartPlace(Schedule.Steps.Count - 1);
    }

    internal PartPlace AddCondition(int step, int wait)
    {
        List<WaitCondition> conditions = Schedule.Steps[step].Waits[wait];
        conditions.Add(new DelayCondition());
        NoteEdit();
        return new PartPlace(step, wait, conditions.Count - 1);
    }

    internal PartPlace AddWait(int step)
    {
        List<List<WaitCondition>> waits = Schedule.Steps[step].Waits;
        waits.Add(new List<WaitCondition> { new DelayCondition() });
        NoteEdit();
        return new PartPlace(step, waits.Count - 1, 0);
    }

    internal void Remove(PartPlace place)
    {
        if (place.IsStep)
        {
            Schedule.Steps.RemoveAt(place.Step);
            if (place.Step < Schedule.Progress)
                Schedule.Progress--;
        }
        else
        {
            List<List<WaitCondition>> waits = Schedule.Steps[place.Step].Waits;
            waits[place.Wait].RemoveAt(place.Condition);
            if (waits[place.Wait].Count == 0)
                waits.RemoveAt(place.Wait);
        }

        NoteEdit();
    }

    internal PartPlace Duplicate(int step)
    {
        Schedule.Steps.Insert(step + 1, Schedule.Steps[step].Copy());
        NoteEdit();
        return new PartPlace(step + 1);
    }

    internal PartPlace Move(int step, int by)
    {
        List<ScheduleStep> steps = Schedule.Steps;
        (steps[step], steps[step + by]) = (steps[step + by], steps[step]);
        NoteEdit();
        return new PartPlace(step + by);
    }

    internal void SwitchLoop()
    {
        Schedule.IsCyclic = !Schedule.IsCyclic;
        NoteEdit();
    }

    internal void GoTo(int step)
    {
        Schedule.Progress = step % Schedule.Steps.Count;
        NoteEdit();
    }
}
