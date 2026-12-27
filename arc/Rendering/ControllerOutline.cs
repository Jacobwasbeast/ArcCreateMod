using Arc.Api.Client.Rendering;
using ArcCreate.Redstone.Controllers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal static class ControllerOutline
{
    private const int Colour = 0xB73C2D;
    private const float Width = 1.0f / 16.0f;

    internal static void Register() => WorldRenderEvents.AfterEntities.Register(Draw);

    private static void Draw(WorldRenderContext context)
    {
        if (context.CameraEntity is not LocalPlayer player ||
            ControllerSession.Of(player) is not { Mode: ControllerMode.Bind } session)
            return;
        BlockState state = player.Level.GetBlockState(session.Link);
        BoxOutline.Draw(context, state.GetBlock().GetShape(state, player.Level, session.Link).Move(session.Link),
            Colour, Width);
    }
}
