using Arc;
using ArcCreate.Equipment.Backtanks;
using ConsolesForever.Client;
using ConsolesForever.Client.Models.Players;
using ConsolesForever.Client.Renderer.Entities.Players;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Packs;

namespace ArcCreate.Hooks;

[Mixin(typeof(PlayerRenderer))]
public static class ArmSleeveHooks
{
    private const float Pixel = 0.0625f;
    private static readonly ResourceLocation s_sleeve = new(CreateMod.Id, "models/armor/netherite_diving_arm");

    [Inject("RenderRightHand", At.Head)]
    public static void CoverRight(PlayerRenderer self, Player player, ref CallbackInfo ci)
    {
        if (!WearsSleeve(player))
            return;
        PlayerModel model = Pose(self, player);
        model.RightSleeve.XRot = 0.0f;
        model.RightSleeve.Render(Pixel, true, false);
        ci.Cancel();
    }

    [Inject("RenderLeftHand", At.Head)]
    public static void CoverLeft(PlayerRenderer self, Player player, ref CallbackInfo ci)
    {
        if (!WearsSleeve(player))
            return;
        PlayerModel model = Pose(self, player);
        model.LeftSleeve.XRot = 0.0f;
        model.LeftSleeve.Render(Pixel, true, false);
        ci.Cancel();
    }

    private static bool WearsSleeve(Player player)
    {
        return player.GetItemSlot(EquipmentSlot.Chest).GetItem() == CreateBacktanks.Netherite;
    }

    private static PlayerModel Pose(PlayerRenderer renderer, Player player)
    {
        var model = (PlayerModel)renderer.GetModel();
        Minecraft.GetInstance().Textures.BindTexture(s_sleeve);
        model.AttackTime = 0.0f;
        model.Crouching = false;
        model.Riding = false;
        model.Swimming = false;
        model.FirstPersonArm = true;
        model.SetupAnim(0.0f, 0.0f, 0.0f, 0.0f, 0.0f, Pixel, player, new SkinAdjustments());
        model.FirstPersonArm = false;
        return model;
    }
}
