using Arc;
using ArcCreate.Equipment.Grips;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Hooks;

[Mixin(typeof(Item))]
public static class GripItemHooks
{
    [ModifyConstant("GetPlayerPOVHitResult", 5.0)]
    public static double AimFurther(double reach, Item self, Level level, Player player, bool useLiquids)
    {
        return reach + ExtendoGripItem.GetExtraReach(player);
    }
}
