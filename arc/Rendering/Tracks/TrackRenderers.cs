using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using ArcCreate.Trains.Aiming;
using ArcCreate.Trains.Placement;
using ArcCreate.Trains.Tracks;

namespace ArcCreate.Rendering.Tracks;

internal static class TrackRenderers
{
    internal static void Register(BlockEntityRendererRegistry renderers)
    {
        ModelLoadingRegistry.Register(TrackModels.Load);
        renderers.Register(CreateTracks.JointType, dispatcher => new JointTrackRenderer());
        BlockEntityRenderData.Register(CreateTracks.JointType, joint => joint.Tilt.Angle);
        JointTrackRenderer.Register();
        JointIndex.Register();
        TrackOutlines.Register();
        ClientTickEvents.EndClientTick.Register(CurveBreaking.Tick);
        ClientTickEvents.EndClientTick.Register(TrackPreview.Tick);
    }
}
