using ArcCreate.Trains.Signals;
using ArcCreate.Trains.Stations;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Building;

internal sealed class TrainSteps
{
    private readonly SceneBuilder _scene;

    internal TrainSteps(SceneBuilder scene)
    {
        _scene = scene;
    }

    internal void RaiseFlag(BlockPos station, bool isRaised)
    {
        _scene.World.ModifyBlockEntityTag(station, tag => StationBlockEntity.ShowTrain(tag, isRaised));
    }

    internal void Signal(BlockPos signal, SignalState state)
    {
        _scene.World.ModifyBlockEntityTag(signal, tag => SignalBlockEntity.ShowState(tag, state));
    }
}
