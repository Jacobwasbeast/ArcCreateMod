using Arc;
using Arc.Api.GameRules;
using ArcCreate.Contraptions.Mounted;
using ArcCreate.Equipment.Toolboxes;
using ArcCreate.Settings.Server;
using ConsolesForever.Items;
using ConsolesForever.Menus.Slots;
using ConsolesForever.Server;

namespace ArcCreate.Hooks;

[Mixin(typeof(ShulkerBoxSlot))]
public static class ShulkerSlotHooks
{
    [Inject("MayPlace", At.Head)]
    public static void RefuseFilledItems(ShulkerBoxSlot self, ItemInstance itemInstance, ref CallbackInfo ci,
        ref bool result)
    {
        bool isAllowed = itemInstance.GetItem() is not CartStructureItem and not ToolboxItem ||
                         itemInstance.GetItem() is CartStructureItem && MinecraftServer.Instance is { } server &&
                         ModGameRules.Of(server).GetBoolean(WorldRules.CartsInContainers);
        if (isAllowed)
            return;
        result = false;
        ci.Cancel();
    }
}
