using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using ArcCreate.Packages;

namespace ArcCreate.Rendering.Packages;

internal static class PackageRenderers
{
    internal static void Register(BlockEntityRendererRegistry renderers)
    {
        ModelLoadingRegistry.Register(PackageParts.Load);
        EntityRendererRegistry.Instance.Register(CreatePackages.EntityType,
            (dispatcher, context) => new PackageRenderer(dispatcher));
        renderers.Register(CreatePackages.PackagerType,
            dispatcher => new PackagerRenderer(PackageParts.PackagerTray));
        renderers.Register(CreatePackages.RepackagerType,
            dispatcher => new PackagerRenderer(PackageParts.RepackagerTray));
    }
}
