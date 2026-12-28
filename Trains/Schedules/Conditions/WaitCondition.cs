using ArcCreate.Notices;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Schedules.Settings;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Schedules.Conditions;

internal abstract class WaitCondition : SchedulePart
{
    protected const string ConditionKeys = Keys + "condition.";

    protected WaitCondition(string name, params PartSetting[] settings) : base(name, settings)
    {
    }

    internal abstract bool IsMet(Train train, CompoundTag progress);

    internal virtual string DescribeWait(Train train, CompoundTag progress)
    {
        return Phrase.Of(ConditionKeys + Name + ".status");
    }
}
