using Arc.Api.Client.Models;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal static class SpinningParts
{
    internal static SpinningPart Shaft { get; } = new("block/shaft", Direction.UP);
    internal static SpinningPart ShaftHalf { get; } = new("block/shaft_half", Direction.South);
    internal static SpinningPart Cogwheel { get; } = new("block/cogwheel", Direction.UP);
    internal static SpinningPart CogwheelShaft { get; } = new("block/cogwheel_shaft", Direction.UP);
    internal static SpinningPart LargeCogwheel { get; } = new("block/large_cogwheel_shaftless", Direction.UP);

    internal static void Load(ModelLoadingContext context)
    {
        SpinningPart.Reload();
        foreach (SpinningPart part in new[] { Shaft, ShaftHalf, Cogwheel, CogwheelShaft, LargeCogwheel })
            part.Request(context);
    }
}
