using Arc;
using ArcCreate.Equipment.Grips;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Hooks;

[Mixin(typeof(EntityPicker))]
public static class GripPickHooks
{
    [ModifyConstant("PickAlongView", 3.0)]
    [ModifyConstant("PickAlongView", 6.0)]
    public static double ReachEntities(double reach, GameRenderer gameRenderer, float partialTick)
    {
        return gameRenderer.GetCamera() is Player player && ExtendoGripItem.IsHeldBy(player)
            ? ExtendoGripItem.GetEntityReach(player)
            : reach;
    }
}
