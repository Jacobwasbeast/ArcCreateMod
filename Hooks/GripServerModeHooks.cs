using Arc;
using ArcCreate.Equipment.Grips;
using ConsolesForever.Server.Players;

namespace ArcCreate.Hooks;

[Mixin(typeof(ServerPlayerGameMode))]
public static class GripServerModeHooks
{
    [ModifyValue("UseItemOn", "Entity::IsSneaking")]
    public static bool UseWhileSneaking(bool isSneaking, ServerPlayerGameMode self)
    {
        return isSneaking && !ExtendoGripItem.LetsSneakUse(self.Player);
    }
}
