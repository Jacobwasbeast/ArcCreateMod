using ConsolesForever.Core;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Rendering.Schematics;

internal static class ViewAim
{
    private const double BlockReach = 75.0;

    internal static BlockPos FindCell(Player player, double airReach)
    {
        Vec3 eye = GetPoint(player, 0.0);
        HitResult hit = player.Level.Clip(eye, GetPoint(player, BlockReach));
        if (hit is not { Type: HitResultType.Block })
        {
            Vec3 point = GetPoint(player, airReach);
            return new BlockPos(point.X, point.Y, point.Z);
        }

        BlockPos pos = hit.AsBlockPos;
        bool isInside = player.Level.GetBlockState(pos).GetBlock().Material.IsReplaceable();
        return isInside ? pos : pos.Relative(hit.Direction);
    }

    internal static Direction FindSide(Player player, AABB box, double reach)
    {
        Vec3 eye = GetPoint(player, 0.0);
        if (!box.Contains(eye))
            return box.Clip(eye, GetPoint(player, reach))?.Direction;
        Vec3 beyond = GetPoint(player, box.MaxX - box.MinX + (box.MaxY - box.MinY) + (box.MaxZ - box.MinZ) + 1.0);
        return box.Clip(beyond, eye)?.Direction;
    }

    private static Vec3 GetPoint(Player player, double distance)
    {
        Vec3 view = player.GetViewVector(1.0f);
        return new Vec3(player.X + view.X * distance, player.Y + player.GetEyeHeight() + view.Y * distance,
            player.Z + view.Z * distance);
    }
}
