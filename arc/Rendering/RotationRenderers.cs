using Arc.Api.Client.Rendering;
using ArcCreate.Relays;

namespace ArcCreate.Rendering;

internal static class RotationRenderers
{
    internal static void Register(BlockEntityRendererRegistry renderers)
    {
        renderers.Register(CreateRotation.SplitShaftType, dispatcher => new ShaftHalvesRenderer());
        renderers.Register(CreateRotation.ChainDriveType, dispatcher => new RelayRenderer());
        renderers.Register(CreateRotation.ChainGearshiftType, dispatcher => new RelayRenderer());
    }
}
