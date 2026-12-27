using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Screens.Clipboards;

internal static class AttackHold
{
    private const int LongestGap = 6;
    private const int LocalPlayers = 4;

    private static readonly (BlockPos Pos, int Tick)[] s_last = new (BlockPos, int)[LocalPlayers];

    internal static bool IsHeld(Player player, BlockPos pos)
    {
        if (player is not LocalPlayer { UserIndex: >= 0 } local)
            return false;
        (BlockPos lastPos, int lastTick) = s_last[local.UserIndex];
        s_last[local.UserIndex] = (pos, player.TickCount);
        int gap = player.TickCount - lastTick;
        return lastPos == pos && gap is >= 0 and <= LongestGap;
    }
}
