using System.Collections.Generic;
using ConsolesForever.Levels.Dimensions;

namespace ArcCreate.Trains.Running;

internal sealed class TrainStatus
{
    private const int MostQueued = 3;
    private const string Keys = "create.train.status.";
    private readonly Train _train;
    private readonly List<TrainMessage> _queued = new();
    private bool _isLost;
    private bool _isOffTrack;
    private bool _lacksDriver;

    internal TrainStatus(Train train)
    {
        _train = train;
    }

    internal void FailNavigation(string key, params string[] arguments) => Report(ref _isLost, key, arguments);

    internal void MissPostbox(string address) => Report(ref _isLost, "no_package_target", address);

    internal void FindPath() => Resolve(ref _isLost, "navigation_success");

    internal void FindDriver() => Resolve(ref _lacksDriver, "found_driver");

    internal void MissDriver(bool hasOther)
    {
        Report(ref _lacksDriver, hasOther ? "opposite_driver" : "missing_driver");
    }

    internal void LeaveTrack(string key) => Report(ref _isOffTrack, key);

    internal void ReturnToTrack() => Resolve(ref _isOffTrack, "back_on_track");

    internal void ForgetTrackProblem() => _isOffTrack = false;

    internal void ForgetScheduleProblems()
    {
        _isLost = false;
        _lacksDriver = false;
    }

    internal void PauseForDriver() => Queue(new TrainMessage(Keys + "paused_for_manual", true));

    internal void Crash()
    {
        Queue(new TrainMessage(Keys + "collision", false));
        if (_train.FindPlace() is { } place)
            Queue(new TrainMessage(Keys + "collision.where", false, DimensionType.GetById(place.Dimension).Name,
                $"{place.Pos.X}, {place.Pos.Y}, {place.Pos.Z}"));
    }

    internal void Tick()
    {
        if (_queued.Count > 0)
            TrainMessages.Send(_train, _queued);
    }

    private void Report(ref bool isKnown, string key, params string[] arguments)
    {
        if (isKnown)
            return;
        isKnown = true;
        Queue(new TrainMessage(Keys + key, false, arguments));
    }

    private void Resolve(ref bool isKnown, string key)
    {
        if (!isKnown)
            return;
        isKnown = false;
        Queue(new TrainMessage(Keys + key, true));
    }

    private void Queue(TrainMessage message)
    {
        _queued.Add(message);
        if (_queued.Count > MostQueued)
            _queued.RemoveAt(0);
    }
}
