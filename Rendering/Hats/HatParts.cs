using Arc.Api.Client.Models;
using ArcCreate.Equipment.Hats;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Hats;

internal static class HatParts
{
    private static readonly SpinningPart s_conductor = new("entity/train_hat", Direction.UP);
    private static readonly SpinningPart s_keeper = new("entity/logistics_hat", Direction.UP);

    internal static void Request(ModelLoadingContext context)
    {
        HatFit.Reload();
        s_conductor.Request(context);
        s_keeper.Request(context);
    }

    internal static SpinningPart Of(Hat hat) => hat == Hat.Conductor ? s_conductor : s_keeper;
}
