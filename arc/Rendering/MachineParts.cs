using Arc.Api.Client.Models;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal static class MachineParts
{
    internal static SpinningPart DrillHead { get; } = new("block/mechanical_drill/head", Direction.South);

    internal static void Request(ModelLoadingContext context)
    {
        DrillHead.Request(context);
    }
}
