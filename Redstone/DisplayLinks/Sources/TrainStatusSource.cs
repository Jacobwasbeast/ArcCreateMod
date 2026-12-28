using ArcCreate.Trains.Schedules;
using ArcCreate.Trains.Stations;

namespace ArcCreate.Redstone.DisplayLinks.Sources;

internal sealed class TrainStatusSource : LineSource
{
    private const int FastRefreshTicks = 20;

    internal TrainStatusSource() : base("train_status")
    {
    }

    internal override int RefreshTicks => FastRefreshTicks;

    protected override string ReadLine(DisplayContext context, DisplaySpace space)
    {
        if (context.SourceEntity is not StationBlockEntity { Station.PresentTrain.Runner: { } runner } ||
            runner.Schedule is not { } schedule || runner.IsPaused ||
            !schedule.IsCyclic && runner.Current == schedule.Steps.Count - 1)
            return "";
        return runner.DescribeWait();
    }

    protected override bool AllowsLabel(DisplayContext context) => false;
}
