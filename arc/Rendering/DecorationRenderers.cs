using Arc.Api.Client.Models;
using ArcCreate.Rendering.Connected;

namespace ArcCreate.Rendering;

internal static class DecorationRenderers
{
    internal static void Register()
    {
        ModelLoadingRegistry.Register(JoinedTextures.Load);
        ModelLoadingRegistry.Register(GirderModels.Load);
        DecorationJoinings.Register();
    }
}
