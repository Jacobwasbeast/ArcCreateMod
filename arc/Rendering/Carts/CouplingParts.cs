using Arc.Api.Client.Models;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Carts;

internal static class CouplingParts
{
    internal static SpinningPart Attachment { get; } = new("entity/minecart_coupling/attachment", Direction.UP);
    internal static SpinningPart Ring { get; } = new("entity/minecart_coupling/ring", Direction.UP);
    internal static SpinningPart Connector { get; } = new("entity/minecart_coupling/connector", Direction.UP);

    internal static void Request(ModelLoadingContext context)
    {
        Attachment.Request(context);
        Ring.Request(context);
        Connector.Request(context);
    }
}
