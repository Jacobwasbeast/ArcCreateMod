using Arc.Api.Client.Rendering;
using ArcCreate.Logistics;

namespace ArcCreate.Rendering;

internal static class LogisticsRenderers
{
    internal static void Register(BlockEntityRendererRegistry renderers)
    {
        renderers.Register(CreateLogistics.SmartChuteType, dispatcher => new SmartChuteRenderer());
        renderers.Register(CreateLogistics.CreativeCrateType, dispatcher => new FilterRenderer());
        renderers.Register(CreateLogistics.EjectorType, dispatcher => new EjectorRenderer());
        EjectorOutlines.Register();
        renderers.Register(CreateLogistics.ItemHatchType, dispatcher => new FilterRenderer());
    }
}
