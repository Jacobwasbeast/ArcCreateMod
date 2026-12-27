using ArcCreate.Equipment.Grips;
using ConsolesForever.Server.Players;

namespace ArcCreate.Advancements;

internal static class HeldGrips
{
    internal static void Search(ServerPlayer player)
    {
        bool isInMain = ExtendoGripItem.IsGrip(player.GetMainHandItem());
        bool isInOff = ExtendoGripItem.IsGrip(player.GetOffhandItem());
        if (isInMain && isInOff)
            BrassAdvancements.DualGrips.AwardTo(player);
        else if (isInMain || isInOff)
            BrassAdvancements.ExtendoGrip.AwardTo(player);
    }
}
