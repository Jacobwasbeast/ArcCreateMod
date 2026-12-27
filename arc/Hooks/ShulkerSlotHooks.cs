using Arc;
using ArcCreate.Contraptions.Mounted;
using ArcCreate.Equipment.Toolboxes;
using ConsolesForever.Items;
using ConsolesForever.Menus.Slots;

namespace ArcCreate.Hooks;

[Mixin(typeof(ShulkerBoxSlot))]
public static class ShulkerSlotHooks
{
    [Inject("MayPlace", At.Head)]
    public static void RefuseFilledItems(ShulkerBoxSlot self, ItemInstance itemInstance, ref CallbackInfo ci,
        ref bool result)
    {
        if (itemInstance.GetItem() is not CartStructureItem and not ToolboxItem)
            return;
        result = false;
        ci.Cancel();
    }
}
