namespace ArcCreate.Trains.Graph;

internal readonly record struct TrackSpot(TrackGraph Graph, EdgeEnds Ends, double Position)
{
    internal TrackEdge Edge => Graph.FindEdge(Ends);
}
