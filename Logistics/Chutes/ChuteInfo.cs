using System.Globalization;
using ArcCreate.Equipment.Goggles.Info;

namespace ArcCreate.Logistics.Chutes;

internal static class ChuteInfo
{
    private const string Prefix = "create.tooltip.chute.";

    internal static void Add(InfoText text, ChuteBlockEntity chute)
    {
        ChuteAir air = chute.Air;
        text.Add().Tell(Prefix + "header");
        if (air.Pull == 0.0f && air.Push == 0.0f)
            text.Add().Tell(Prefix + "no_fans_attached", InfoColour.Grey);
        if (air.Pull != 0.0f)
            text.Add().Tell(Prefix + (air.Pull > 0.0f ? "fans_pull_up" : "fans_push_down"), InfoColour.Grey);
        if (air.Push != 0.0f)
            text.Add().Tell(Prefix + (air.Push > 0.0f ? "fans_push_up" : "fans_pull_down"), InfoColour.Grey);
        text.Add().Say("-> ", InfoColour.Yellow)
            .Tell(Prefix + (air.Motion < 0.0f ? "items_move_down" : "items_move_up"), InfoColour.Yellow);
        if (!chute.Item.IsEmpty())
            text.Add().Tell(Prefix + "contains", InfoColour.Green, chute.Item.GetHoverName(),
                chute.Item.GetCount().ToString(CultureInfo.InvariantCulture));
    }
}
