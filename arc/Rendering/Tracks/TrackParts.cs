using Arc.Api.Client.Models;
using ArcCreate.Trains.Graph;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Tracks;

internal static class TrackParts
{
    internal static SpinningPart SignalOn { get; } = new("block/track_signal/indicator_on", Direction.UP);
    internal static SpinningPart SignalOff { get; } = new("block/track_signal/indicator_off", Direction.UP);
    internal static SpinningPart SignalMarker { get; } = new("block/track_overlay/signal", Direction.UP);
    internal static SpinningPart DoubleMarker { get; } = new("block/track_overlay/signal_dual", Direction.UP);
    internal static SpinningPart StationMarker { get; } = new("block/track_overlay/station", Direction.UP);
    internal static SpinningPart ObserverMarker { get; } = new("block/track_overlay/observer", Direction.UP);

    internal static SpinningPart FindMarker(EdgePointKind kind)
    {
        return kind == EdgePointKind.Signal ? SignalMarker : StationMarker;
    }

    internal static void Request(ModelLoadingContext context)
    {
        foreach (SpinningPart part in new[]
                     { SignalOn, SignalOff, SignalMarker, DoubleMarker, StationMarker, ObserverMarker })
            part.Request(context);
    }
}
