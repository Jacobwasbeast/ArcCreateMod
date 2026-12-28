using Arc;
using ArcCreate.Contraptions.Mounted;
using ArcCreate.Equipment.Toolboxes;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Hooks;

[Mixin(typeof(ShulkerBoxBlockEntity))]
public static class ShulkerBoxHooks
{
    [Inject("CanPlaceItemThroughFace", At.Head)]
    public static void RefuseFilledItems(ShulkerBoxBlockEntity self, int slot, ItemInstance item, Direction face,
        ref CallbackInfo ci, ref bool result)
    {
        if (item.GetItem() is not CartStructureItem and not ToolboxItem)
            return;
        result = false;
        ci.Cancel();
    }
}
