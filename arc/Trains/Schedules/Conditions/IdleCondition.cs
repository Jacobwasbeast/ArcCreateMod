using ArcCreate.Trains.Running;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Schedules.Conditions;

internal sealed class IdleCondition : TimedCondition
{
    internal IdleCondition() : base("idle")
    {
    }

    internal override bool IsMet(Train train, CompoundTag progress) => train.Runner.Cargo.IdleTicks > Ticks;

    protected override int CountTicks(Train train, CompoundTag progress) => train.Runner.Cargo.IdleTicks;
}
