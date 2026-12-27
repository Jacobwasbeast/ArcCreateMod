using System.Collections.Generic;

namespace ArcCreate.Redstone.Controllers;

internal static class LecternUsers
{
    private static readonly Dictionary<string, LecternControllerBlockEntity> s_lecterns = new();

    internal static bool IsUsing(string player, LecternControllerBlockEntity except)
    {
        return s_lecterns.TryGetValue(player, out LecternControllerBlockEntity lectern) && lectern != except &&
               !lectern.IsRemoved();
    }

    internal static void Set(string player, LecternControllerBlockEntity lectern) => s_lecterns[player] = lectern;

    internal static void Remove(string player, LecternControllerBlockEntity lectern)
    {
        if (s_lecterns.TryGetValue(player, out LecternControllerBlockEntity used) && used == lectern)
            s_lecterns.Remove(player);
    }

    internal static void Clear() => s_lecterns.Clear();
}
