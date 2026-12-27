using Arc;
using ArcCreate.Equipment.Grips;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items.Tools;

namespace ArcCreate.Hooks;

[Mixin(typeof(BucketItem))]
public static class GripBucketHooks
{
    [Inject("PickRange", At.Return)]
    public static void AimFurther(Player player, ref CallbackInfo ci, ref double result)
    {
        result += ExtendoGripItem.GetExtraReach(player);
    }
}
