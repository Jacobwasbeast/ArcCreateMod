using System.Collections.Generic;
using Arc.Api.Client.Event.Lifecycle;
using ArcCreate.Trains.Tracks;

namespace ArcCreate.Trains.Aiming;

internal static class JointIndex
{
    internal static HashSet<JointTrackBlockEntity> Loaded { get; } = new();

    internal static void Register()
    {
        ClientBlockEntityEvents.BlockEntityLoad.Register((entity, level) =>
        {
            if (entity is JointTrackBlockEntity joint)
                Loaded.Add(joint);
        });
        ClientBlockEntityEvents.BlockEntityUnload.Register((entity, level) =>
        {
            if (entity is JointTrackBlockEntity joint)
                Loaded.Remove(joint);
        });
    }
}
