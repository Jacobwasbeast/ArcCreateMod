using ArcCreate.Materials;
using ConsolesForever.Items;

namespace ArcCreate.Advancements;

internal static class CasingAdvancements
{
    internal static Advancement Find(ItemInstance casing)
    {
        if (casing.GetItem() is not BlockItem item)
            return null;
        if (item.Block == CreateMaterials.AndesiteCasing)
            return AndesiteAdvancements.AndesiteCasing;
        if (item.Block == CreateMaterials.BrassCasing)
            return BrassAdvancements.BrassCasing;
        if (item.Block == CreateMaterials.CopperCasing)
            return CopperAdvancements.CopperCasing;
        return item.Block == CreateMaterials.RailwayCasing ? TrainAdvancements.RailwayCasing : null;
    }
}
