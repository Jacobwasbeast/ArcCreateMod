using Arc;
using ArcCreate.Equipment.Gadgets;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Models.Players;
using ConsolesForever.Client.Renderer.Entities.Players;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Hooks;

[Mixin(typeof(PlayerRendererLocal))]
public static class ArmPoseHooks
{
    [Inject("GetArmPose", At.Return)]
    public static void AimTool(Player player, InteractionHand hand, float partialTicks, PlayerModel model,
        ref CallbackInfo ci, ref ArmPose result)
    {
        if (!player.Swinging && player.GetItemInHand(hand).GetItem() is ISteadyTool)
            result = ArmPose.CrossbowHold;
    }
}
