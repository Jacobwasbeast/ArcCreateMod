using ArcCreate.Trains.Running;
using ConsolesForever.Core;
using ConsolesForever.Nbt;
using ConsolesForever.Server;
using ConsolesForever.Server.Levels;

namespace ArcCreate.Trains.Schedules.Conditions;

internal abstract class StationCondition : WaitCondition
{
    protected StationCondition(string name) : base(name)
    {
    }

    internal override string Summary => Notices.Phrase.Of(ConditionKeys + Name);

    internal override bool IsMet(Train train, CompoundTag progress)
    {
        return train.Station is { } station &&
               MinecraftServer.Instance.GetLevel(station.BlockDimension) is { } level &&
               IsMet(level, station.BlockPos);
    }

    protected abstract bool IsMet(ServerLevel level, BlockPos station);
}
