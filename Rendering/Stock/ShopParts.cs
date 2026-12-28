using Arc.Api.Client.Models;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Stock;

internal static class ShopParts
{
    internal static SpinningPart SideTag { get; } = new("block/table_cloth/price_tag_side", Direction.North);
    internal static SpinningPart TopTag { get; } = new("block/table_cloth/price_tag_top", Direction.North);

    internal static void Request(ModelLoadingContext context)
    {
        SideTag.Request(context);
        TopTag.Request(context);
    }
}
