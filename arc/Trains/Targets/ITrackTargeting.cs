using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Trains.Targets;

internal interface ITrackTargeting
{
    BlockPos Pos { get; }
    Level Level { get; }
    TrackTarget Target { get; }
}
