using ArcCreate.Trains.Curves;

namespace ArcCreate.Trains.Placement;

internal sealed class TrackPlan
{
    internal const string NotEnoughTracks = "not_enough_tracks";
    internal const string NotEnoughPavement = "not_enough_pavement";

    internal TrackPlan(TrackRun first, TrackRun second, Curve curve, string problem)
    {
        First = first;
        Second = second;
        Curve = curve;
        Problem = problem;
    }

    internal TrackRun First { get; }
    internal TrackRun Second { get; }
    internal Curve Curve { get; private set; }
    internal string Problem { get; private set; }
    internal bool IsValid => Problem == null;
    internal bool HasCost => Problem is null or NotEnoughTracks or NotEnoughPavement;
    internal int Tracks { get; set; }
    internal int Pavement { get; set; }

    internal void Refuse(string problem)
    {
        Problem = problem;
        Curve = null;
    }
}
