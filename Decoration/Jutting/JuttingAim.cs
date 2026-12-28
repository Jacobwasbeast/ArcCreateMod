using System.Collections.Generic;
using Arc.Api.Client.Event.Lifecycle;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcCreate.Decoration.Jutting;

internal static class JuttingAim
{
    private const double Margin = 2.0;
    private static readonly HashSet<BlockEntity> s_loaded = new();

    internal static void Register()
    {
        ClientBlockEntityEvents.BlockEntityLoad.Register((entity, level) =>
        {
            if (entity is IJuttingEntity)
                s_loaded.Add(entity);
        });
        ClientBlockEntityEvents.BlockEntityUnload.Register((entity, level) => s_loaded.Remove(entity));
    }

    internal static void Pick(Minecraft game, Entity camera, float partialTick)
    {
        if (s_loaded.Count == 0 || camera == null || game.Level == null)
            return;
        Vec3 eye = camera.GetEyePosition(partialTick);
        Vec3 view = camera.GetViewVector(partialTick);
        double reach = game.GameMode.GetPickRange();
        if (game.HitResult is { Type: not HitResultType.Miss } hit)
            reach = hit.Location.DistanceTo(eye);
        foreach (BlockEntity entity in s_loaded)
        {
            BlockPos pos = entity.GetBlockPos();
            if (entity.Level != camera.Level || entity.IsRemoved() ||
                pos.DistSqr(eye.X, eye.Y, eye.Z) > (reach + Margin) * (reach + Margin))
                continue;
            AABB box = ((IJuttingEntity)entity).AimedBox;
            Vec3 from = eye.Subtract(pos.X, pos.Y, pos.Z);
            if (box.Contains(from) ||
                box.Clip(from, from.Add(view.X * reach, view.Y * reach, view.Z * reach)) is not { } found)
                continue;
            reach = found.Location.DistanceTo(from);
            game.HitResult = new HitResult(found.Location.Add(pos.X, pos.Y, pos.Z), found.Direction, pos);
        }
    }
}
