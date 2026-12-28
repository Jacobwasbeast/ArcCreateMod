using Arc.Api.Client.Rendering;
using ArcCreate.Redstone.DisplayLinks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering;

internal static class DisplayTargetOutline
{
    private const int Colour = 0xFFCB74;
    private const float Width = 1.0f / 16.0f;

    internal static void Register() => WorldRenderEvents.AfterEntities.Register(Draw);

    private static void Draw(WorldRenderContext context)
    {
        if (context.CameraEntity is not LocalPlayer player ||
            player.GetMainHandItem() is not { } held || held.GetItem() is not DisplayLinkItem ||
            DisplayLinkItem.GetTarget(held) is not { } pos || !player.Level.HasChunkAt(pos))
            return;
        BoxOutline.Draw(context, GetBounds(player.Level, pos), Colour, Width);
    }

    private static AABB GetBounds(Level level, BlockPos pos)
    {
        if (DisplayTargets.At(level, pos) is { } target)
            return target.GetBounds(level, pos);
        BlockState state = level.GetBlockState(pos);
        return state.GetBlock().GetShape(state, level, pos).Move(pos);
    }
}
