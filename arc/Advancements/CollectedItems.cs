using System.Collections.Generic;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Server.Players;

namespace ArcCreate.Advancements;

internal static class CollectedItems
{
    private static readonly Dictionary<Item, Advancement> s_advancements = new();

    internal static void Add(Item item, Advancement advancement) => s_advancements.Add(item, advancement);

    internal static void Search(ServerPlayer player)
    {
        Inventory inventory = player.Inventory;
        for (uint slot = 0; slot < inventory.GetContainerSize(); slot++)
        {
            ItemInstance stack = inventory.GetItem(slot);
            if (!stack.IsEmpty() && s_advancements.TryGetValue(stack.GetItem(), out Advancement advancement))
                advancement.AwardTo(player);
        }
    }
}
