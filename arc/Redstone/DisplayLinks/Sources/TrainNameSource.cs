using ArcCreate.Trains.Observers;

namespace ArcCreate.Redstone.DisplayLinks.Sources;

internal sealed class TrainNameSource : LineSource
{
    private const int SlowRefreshTicks = 400;

    internal TrainNameSource() : base("observed_train_name")
    {
    }

    internal override int RefreshTicks => SlowRefreshTicks;

    protected override string ReadLine(DisplayContext context, DisplaySpace space)
    {
        return (context.SourceEntity as TrackObserverBlockEntity)?.PassingTrain?.ShownName ?? "";
    }
}
