using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcCreate.Schematics.Blueprints;

public sealed class QuillItem : Item
{
    public QuillItem()
    {
        SetMaxStackSize(1);
    }

    internal static bool IsHeldBy(Player player) => player.GetMainHandItem().GetItem() is QuillItem;
}
