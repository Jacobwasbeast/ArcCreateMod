using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using ArcCreate.Stock.Gauges;

namespace ArcCreate.Rendering.Stock.Gauges;

internal static class GaugeRenderers
{
    internal static void Register(BlockEntityRendererRegistry renderers)
    {
        ModelLoadingRegistry.Register(GaugeParts.Load);
        renderers.Register(CreateGauges.GaugeType, dispatcher => new FactoryGaugeRenderer(dispatcher));
        GaugeOutlines.Register();
    }
}
