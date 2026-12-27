using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Rendering;
using Arc.Api.Event.Player;
using ArcCreate.Logistics.Ejectors;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal static class EjectorOutlines
{
    private const int TargetColor = 0xFFCB74;
    private const float Width = 1.0f / 16.0f;

    internal static void Register()
    {
        EjectorAim.Register();
        EjectorRide.Register();
        ClientTickEvents.EndClientTick.Register(EjectorAim.Tick);
        AttackBlockCallback.Event.Register(EjectorAim.Deselect);
        WorldRenderEvents.AfterEntities.Register(Draw);
    }

    private static void Draw(WorldRenderContext context)
    {
        if (context.CameraEntity is not LocalPlayer player)
            return;
        EjectorAim aim = EjectorAim.Of(player.UserIndex);
        if (aim.Target is { } target)
            BoxOutline.DrawBlock(context, player.Level, target, TargetColor, Width);
        if (aim.Start is { } start)
            BoxOutline.Draw(context, AABB.NewTemp(start.X, start.Y, start.Z, start.X + 1.0, start.Y, start.Z + 1.0),
                aim.Color, Width);
    }
}
