using System;
using System.Collections.Generic;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Schedules;

internal sealed class Schedule
{
    internal const int MostParts = 128;
    private const string StepsTag = "Entries";
    private const string CyclicTag = "Cyclic";
    private const string ProgressTag = "Progress";

    private int _progress;

    internal List<ScheduleStep> Steps { get; } = new();
    internal bool IsCyclic { get; set; } = true;

    internal int Progress
    {
        get => Steps.Count == 0 ? 0 : Math.Clamp(_progress, 0, Steps.Count - 1);
        set => _progress = value;
    }

    internal bool IsFull
    {
        get
        {
            int count = 0;
            foreach (ScheduleStep step in Steps)
                count += step.PartCount;
            return count >= MostParts;
        }
    }

    internal CompoundTag Save()
    {
        var steps = new ListTag();
        foreach (ScheduleStep step in Steps)
            steps.Add(step.Save());
        var tag = new CompoundTag();
        tag.Put(StepsTag, steps);
        tag.PutBoolean(CyclicTag, IsCyclic);
        tag.PutInt(ProgressTag, Progress);
        return tag;
    }

    internal static Schedule Load(CompoundTag tag)
    {
        var schedule = new Schedule { IsCyclic = tag.GetBoolean(CyclicTag) };
        ListTag steps = tag.GetList(StepsTag, Tag.TagCompound);
        for (int i = 0; i < steps.Size() && !schedule.IsFull; i++)
            if (ScheduleStep.Load(steps.GetCompound(i)) is { } step)
                schedule.Steps.Add(step);
        schedule.Progress = tag.GetInt(ProgressTag);
        return schedule;
    }
}
