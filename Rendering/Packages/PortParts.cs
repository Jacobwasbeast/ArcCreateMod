using Arc.Api.Client.Models;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Packages;

internal static class PortParts
{
    internal static SpinningPart Body { get; } = new("block/package_frogport/body", Direction.North);
    internal static SpinningPart Head { get; } = new("block/package_frogport/head", Direction.North);
    internal static SpinningPart Tongue { get; } = new("block/package_frogport/tongue", Direction.North);
    internal static SpinningPart Flag { get; } = new("block/package_postbox/flag", Direction.North);

    internal static void Load(ModelLoadingContext context)
    {
        Body.Request(context);
        Head.Request(context);
        Tongue.Request(context);
        Flag.Request(context);
    }
}
