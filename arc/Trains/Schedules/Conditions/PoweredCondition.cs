using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Server.Levels;

namespace ArcCreate.Trains.Schedules.Conditions;

internal sealed class PoweredCondition : StationCondition
{
    internal PoweredCondition() : base("powered")
    {
    }

    internal override ItemInstance Icon => new(Items.Redstone);

    protected override bool IsMet(ServerLevel level, BlockPos station)
    {
        return level.HasChunkAt(station) && level.HasNeighborSignal(station);
    }
}
