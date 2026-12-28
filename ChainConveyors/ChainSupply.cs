using ArcCreate.Logistics;
using ConsolesForever.Blocks;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcCreate.ChainConveyors;

internal static class ChainSupply
{
    internal static Item Chain => Item.ByBlock(Blocks.Chain);

    internal static bool IsChain(ItemInstance stack) => stack.GetItem() == Chain;

    internal static bool Has(Player player, int count) => PlayerSupply.Has(player, Chain, count);

    internal static void Take(Player player, int count) => PlayerSupply.Take(player, Chain, count);

    internal static void Return(Player player, int count)
    {
        if (!player.Abilities.Instabuild)
            PlayerSupply.Give(player, Chain, count);
    }
}
