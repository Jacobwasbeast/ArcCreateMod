using ArcCreate.Trains.Running;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Schedules.Conditions;

internal sealed class DelayCondition : TimedCondition
{
    private const string TimeTag = "Time";

    internal DelayCondition() : base("delay")
    {
    }

    internal override bool IsMet(Train train, CompoundTag progress)
    {
        int time = progress.GetInt(TimeTag);
        if (time >= Ticks)
            return true;
        progress.PutInt(TimeTag, time + 1);
        return false;
    }

    protected override int CountTicks(Train train, CompoundTag progress) => progress.GetInt(TimeTag);
}
