using System.Collections.Generic;
using Arc.Api.Client.Event.Lifecycle;

namespace ArcCreate.ChainConveyors;

internal static class ConveyorIndex
{
    internal static List<ChainConveyorBlockEntity> Loaded { get; } = new();

    internal static void Register()
    {
        ClientBlockEntityEvents.BlockEntityLoad.Register((entity, level) =>
        {
            if (entity is ChainConveyorBlockEntity conveyor && !Loaded.Contains(conveyor))
                Loaded.Add(conveyor);
        });
        ClientBlockEntityEvents.BlockEntityUnload.Register((entity, level) =>
        {
            if (entity is ChainConveyorBlockEntity conveyor)
                Loaded.Remove(conveyor);
        });
    }
}
