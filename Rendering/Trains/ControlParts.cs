using Arc.Api.Client.Models;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Trains;

internal static class ControlParts
{
    internal static SpinningPart Cover { get; } = new("block/controls/train/cover", Direction.UP);
    internal static SpinningPart Lever { get; } = new("block/controls/train/lever", Direction.UP);

    internal static void Request(ModelLoadingContext context)
    {
        Cover.Request(context);
        Lever.Request(context);
    }
}
