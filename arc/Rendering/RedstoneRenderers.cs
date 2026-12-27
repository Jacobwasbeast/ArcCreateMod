using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using ArcCreate.Redstone;

namespace ArcCreate.Rendering;

internal static class RedstoneRenderers
{
    internal static void Register()
    {
        ModelLoadingRegistry.Register(AnalogLeverRenderer.Load);
        ModelLoadingRegistry.Register(PulseRenderer.Load);
        BlockEntityRendererRegistry renderers = BlockEntityRendererRegistry.Instance;
        renderers.Register(CreateRedstone.AnalogLeverType, dispatcher => new AnalogLeverRenderer());
        renderers.Register(CreateRedstone.PulseRepeaterType, dispatcher => new PulseRenderer());
        renderers.Register(CreateRedstone.PulseExtenderType, dispatcher => new PulseRenderer());
        renderers.Register(CreateRedstone.PulseTimerType, dispatcher => new PulseRenderer());
    }
}
