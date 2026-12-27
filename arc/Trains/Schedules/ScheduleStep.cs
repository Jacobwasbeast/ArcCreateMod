using System.Collections.Generic;
using ArcCreate.Trains.Schedules.Conditions;
using ArcCreate.Trains.Schedules.Instructions;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Schedules;

internal sealed class ScheduleStep
{
    private const string InstructionTag = "Instruction";
    private const string WaitsTag = "Conditions";

    internal ScheduleStep(Instruction instruction)
    {
        Instruction = instruction;
    }

    internal Instruction Instruction { get; set; }
    internal List<List<WaitCondition>> Waits { get; } = new();

    internal int PartCount
    {
        get
        {
            int count = 1;
            foreach (List<WaitCondition> wait in Waits)
                count += wait.Count;
            return count;
        }
    }

    internal void PrepareWaits()
    {
        if (Instruction.HasWait && Waits.Count == 0)
            Waits.Add(new List<WaitCondition> { new DelayCondition() });
    }

    internal ScheduleStep Copy() => Load(Save());

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.Put(InstructionTag, Instruction.Save());
        var waits = new ListTag();
        for (int i = 0; i < Waits.Count && Instruction.HasWait; i++)
        {
            var conditions = new ListTag();
            foreach (WaitCondition condition in Waits[i])
                conditions.Add(condition.Save());
            waits.Add(conditions);
        }

        tag.Put(WaitsTag, waits);
        return tag;
    }

    internal static ScheduleStep Load(CompoundTag tag)
    {
        if (ScheduleParts.Instructions.Load(tag.GetCompound(InstructionTag)) is not Instruction instruction)
            return null;
        var step = new ScheduleStep(instruction);
        ListTag waits = tag.GetList(WaitsTag, Tag.TagList);
        for (int i = 0; i < waits.Size(); i++)
        {
            var wait = new List<WaitCondition>();
            if (waits.Get(i) is not ListTag conditions)
                continue;
            for (int j = 0; j < conditions.Size(); j++)
                if (ScheduleParts.Conditions.Load(conditions.GetCompound(j)) is WaitCondition condition)
                    wait.Add(condition);
            if (wait.Count > 0)
                step.Waits.Add(wait);
        }

        step.PrepareWaits();
        return step;
    }
}
