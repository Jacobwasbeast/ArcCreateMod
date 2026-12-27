using Arc;
using ArcCreate.Materials.Legends;
using ConsolesForever.Entities;

namespace ArcCreate.Hooks;

[Mixin(typeof(ItemEntity))]
public static class DroppedItemHooks
{
    [Inject("Tick", At.Return)]
    public static void TickLegend(ItemEntity self, ref CallbackInfo ci)
    {
        if (!self.Removed && self.GetItem().GetItem() is IDroppedItem item)
            item.TickDropped(self);
    }
}
