using Arc.Api.Client.Particles;
using Arc.Api.Client.Rendering;
using ArcCreate.Stock;

namespace ArcCreate.Rendering.Stock;

internal static class StockRenderers
{
    internal static void Register(BlockEntityRendererRegistry renderers)
    {
        renderers.Register(CreateStock.LinkType, dispatcher => new StockLinkRenderer());
        ParticleFactoryRegistry.Instance.Register(CreateStock.Waves, sprites => new WavesProvider(sprites));
        NetworkOutline.Register();
    }
}
