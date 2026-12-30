using Arc.Api.Client.Models;

namespace ArcCreate.Rendering;

internal static class ModelLoads
{
    internal static int Count { get; private set; }

    internal static void Register() => ModelLoadingRegistry.Register(context => Count++);
}
