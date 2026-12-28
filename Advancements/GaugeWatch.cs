using ArcCreate.Gauges;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Server.Players;

namespace ArcCreate.Advancements;

internal static class GaugeWatch
{
    private const string GogglesId = "create:goggles";
    private const double Reach = 5.0;
    private const float FullStress = 1.0f;

    private static Item s_goggles;

    internal static void Register() => s_goggles = AdvancementPage.FindItem(GogglesId);

    internal static void Search(ServerPlayer player)
    {
        if (s_goggles == null || player.GetItemSlot(EquipmentSlot.Head).GetItem() != s_goggles)
            return;
        Vec3 eyes = Vec3.NewTemp(player.X, player.Y + player.GetEyeHeight(), player.Z);
        Vec3 look = player.GetLookAngle();
        HitResult hit = player.Level.Clip(eyes,
            Vec3.NewTemp(eyes.X + look.X * Reach, eyes.Y + look.Y * Reach, eyes.Z + look.Z * Reach));
        if (hit is not { Type: HitResultType.Block } ||
            player.Level.GetBlockEntity(hit.AsBlockPos) is not StressometerBlockEntity gauge)
            return;
        AndesiteAdvancements.Stressometer.AwardTo(player);
        if (gauge.Target == FullStress)
            AndesiteAdvancements.FullStress.AwardTo(player);
    }
}
