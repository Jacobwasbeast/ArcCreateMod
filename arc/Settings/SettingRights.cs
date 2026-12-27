using ConsolesForever.Core;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Settings;

internal static class SettingRights
{
    private const double Reach = 20.0;

    internal static bool MayChange(Player player) => player.Abilities.MayBuild && !player.IsSpectator();

    internal static bool MayChange(Player player, BlockPos pos)
    {
        return MayChange(player) && pos.DistSqr(player.X, player.Y, player.Z) <= Reach * Reach &&
               player.Level.HasChunkAt(pos);
    }
}
