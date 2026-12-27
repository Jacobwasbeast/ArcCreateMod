using System.Collections.Generic;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Trains.Placement;

internal static class StretchedTurns
{
    private static readonly HashSet<string> s_holders = new();

    internal static bool IsHeld(Player player) => s_holders.Contains(player.GetUUID());

    internal static void Set(Player player, bool isHeld)
    {
        if (isHeld)
            s_holders.Add(player.GetUUID());
        else
            s_holders.Remove(player.GetUUID());
    }

    internal static void Clear() => s_holders.Clear();
}
