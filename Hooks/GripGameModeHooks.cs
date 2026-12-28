using Arc;
using ArcCreate.Equipment.Grips;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Hooks;

[Mixin(typeof(MultiPlayerGameMode))]
public static class GripGameModeHooks
{
    [Inject("GetPickRange", At.Return)]
    public static void ReachBlocks(MultiPlayerGameMode self, ref CallbackInfo ci, ref double result)
    {
        if (self.Minecraft.Player is { } player)
            result += ExtendoGripItem.GetExtraReach(player);
    }

    [ModifyValue("UseItemOnCore", "Entity::IsSneaking")]
    public static bool UseWhileSneaking(bool isSneaking, MultiPlayerGameMode self, Player player, Level level,
        BlockPos pos, Direction direction, Vec3 hit, InteractionHand hand, bool simulate, bool[] used)
    {
        return isSneaking && !ExtendoGripItem.LetsSneakUse(player);
    }
}
