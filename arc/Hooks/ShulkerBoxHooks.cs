using Arc;
using ArcCreate.Contraptions.Mounted;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Hooks;

[Mixin(typeof(ShulkerBoxBlockEntity))]
public static class ShulkerBoxHooks
{
    [Inject("CanPlaceItemThroughFace", At.Head)]
    public static void RefuseStructures(ShulkerBoxBlockEntity self, int slot, ItemInstance item, Direction face,
        ref CallbackInfo ci, ref bool result)
    {
        if (item.GetItem() is not CartStructureItem)
            return;
        result = false;
        ci.Cancel();
    }
}
