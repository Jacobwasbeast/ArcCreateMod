using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using ArcCreate.Trains.Aiming;
using ArcCreate.Trains.Observers;
using ArcCreate.Trains.Placement;
using ArcCreate.Trains.Relocation;
using ArcCreate.Trains.Signals;
using ArcCreate.Trains.Targets;
using ArcCreate.Trains.Tracks;

namespace ArcCreate.Rendering.Tracks;

internal static class TrackRenderers
{
    internal static void Register(BlockEntityRendererRegistry renderers)
    {
        ModelLoadingRegistry.Register(TrackModels.Load);
        renderers.Register(CreateTracks.JointType, dispatcher => new JointTrackRenderer());
        renderers.Register(CreateSignals.SignalType, dispatcher => new SignalRenderer());
        renderers.Register(CreateObservers.ObserverType, dispatcher => new ObserverRenderer());
        BlockEntityRenderData.Register(CreateTracks.JointType, joint => joint.Tilt.Angle);
        JointTrackRenderer.Register();
        JointIndex.Register();
        TrackOutlines.Register();
        RelocationOutline.Register();
        RelocationPick.Register();
        ClientTickEvents.EndClientTick.Register(RelocationPick.Tick);
        ClientTickEvents.EndClientTick.Register(CurveBreaking.Tick);
        ClientTickEvents.EndClientTick.Register(TrackPreview.Tick);
        ClientTickEvents.EndClientTick.Register(TargetPreview.Tick);
    }
}
