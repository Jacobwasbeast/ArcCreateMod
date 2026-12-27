using Arc;
using ArcCreate.ChainConveyors;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Packs;

namespace ArcCreate.Hooks;

[Mixin(typeof(HumanoidModel))]
public static class HangingPlayerHooks
{
    [Inject("SetupAnim", At.Return)]
    public static void Pose(HumanoidModel self, float limbSwing, float limbSwingAmount, float ageInTicks,
        float netHeadYaw, float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments,
        ref CallbackInfo ci)
    {
        if (entity is Player player && !self.FirstPersonArm)
            HangingPose.Update(self, player, ageInTicks);
    }
}
