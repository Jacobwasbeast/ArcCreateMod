using ConsolesForever.Items;

namespace ArcCreate.Packages.Ports;

internal static class PortHands
{
    internal static bool IsFrogport(ItemInstance held) => held.GetItem() is BlockItem { Block: FrogportBlock };

    internal static bool IsPostbox(ItemInstance held) => held.GetItem() is BlockItem { Block: PostboxBlock };
}
