using Arc;
using ArcCreate.Equipment.Gadgets;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcCreate.Hooks;

[Mixin(typeof(LivingEntity))]
public static class SteadySwingHooks
{
    [Inject("Swing", At.Head)]
    public static void KeepSteady(LivingEntity self, InteractionHand hand, ref CallbackInfo ci, ref bool result)
    {
        if (self.GetItemInHand(hand).GetItem() is not ISteadyTool)
            return;
        result = false;
        ci.Cancel();
    }
}
