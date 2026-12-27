using Arc.Api.Client.Rendering;
using ArcCreate.Stock.Gauges;
using ConsolesForever.Client.Players;

namespace ArcCreate.Rendering.Stock.Gauges;

internal static class GaugeOutlines
{
    private const int DarkColour = 0x38B764;
    private const int BrightColour = 0xA7F070;
    private const int TargetColour = 0xEEEEEE;
    private const int BlinkTicks = 8;
    private const float Width = 1.0f / 16.0f;

    internal static void Register() => WorldRenderEvents.AfterEntities.Register(Draw);

    private static void Draw(WorldRenderContext context)
    {
        if (context.CameraEntity is not LocalPlayer { UserIndex: >= 0 } player ||
            GaugeWiring.Of(player.UserIndex).Follow(player) is not { } panel)
            return;
        GaugeFrame frame = GaugeFrame.Of(player.Level.GetBlockState(panel.Gauge.Pos));
        Draw(context, frame, panel.Place, player.Level.GetGameTime() / BlinkTicks % 2 == 0 ? DarkColour : BrightColour);
        if (GaugeWiring.Of(player.UserIndex).FindTarget(player, panel) is { } target)
            Draw(context, frame, target, TargetColour);
    }

    private static void Draw(WorldRenderContext context, GaugeFrame frame, GaugePlace place, int colour)
    {
        BoxOutline.Draw(context, GaugeSlots.GetBox(frame, place.Slot).Move(place.Pos), colour, Width);
    }
}
