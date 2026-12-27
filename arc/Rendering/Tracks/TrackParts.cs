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

    internal static SpinningPart LampPanel { get; } = new("block/track_signal/panel", Direction.UP);
    internal static SpinningPart LampCore { get; } = new("block/track_signal/white_cube", Direction.UP);
    internal static LampParts RedLamp { get; } = new("red", true);
    internal static LampParts YellowLamp { get; } = new("yellow", false);
    internal static LampParts GreenLamp { get; } = new("white", true);

    internal static SpinningPart AssemblyMarker { get; } = new("block/track_overlay/assembling", Direction.UP);
    internal static SpinningPart RaisedFlag { get; } = new("block/track_station/flag_on", Direction.UP);
    internal static SpinningPart LoweredFlag { get; } = new("block/track_station/flag_off", Direction.UP);
    internal static SpinningPart AssemblyFlag { get; } = new("block/track_station/flag_assemble", Direction.UP);

    internal static SpinningPart FindMarker(EdgePointKind kind)
    {
        if (kind == EdgePointKind.Signal)
            return SignalMarker;
        return kind == EdgePointKind.Observer ? ObserverMarker : StationMarker;
    }

    internal static void Request(ModelLoadingContext context)
    {
        foreach (SpinningPart part in new[]
                 {
                     SignalOn, SignalOff, SignalMarker, DoubleMarker, StationMarker, ObserverMarker, AssemblyMarker,
                     RaisedFlag, LoweredFlag, AssemblyFlag, LampPanel, LampCore
                 })
            part.Request(context);
        RedLamp.Request(context);
        YellowLamp.Request(context);
        GreenLamp.Request(context);
    }
}
