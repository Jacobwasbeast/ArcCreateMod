using Arc.Api.Client.Networking;
using Arc.Api.Client.Rendering;
using ArcCreate.Commands;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering;

internal static class HighlightOutline
{
    private const int Colour = 0xEEEEEE;
    private const float Width = 1.0f / 32.0f;
    private const int Duration = 200;
    private const int Pads = 4;

    private static readonly BlockPos?[] s_spots = new BlockPos?[Pads];
    private static readonly long[] s_ends = new long[Pads];

    internal static void Register()
    {
        ClientPlayNetworking.RegisterGlobalReceiver(HighlightCommand.Channel, (client, handler, buffer, sender) =>
        {
            BlockPos pos = buffer.ReadBlockPos();
            foreach (LocalPlayer player in client.LocalPlayers)
                if (player is { UserIndex: >= 0 } && player.PacketListener == handler)
                    Show(player.UserIndex, player.Level, pos);
        });
        ClientPlayConnectionEvents.Disconnect.Register((handler, client) => System.Array.Clear(s_spots));
        WorldRenderEvents.AfterEntities.Register(Draw);
    }

    private static void Show(int pad, Level level, BlockPos pos)
    {
        s_spots[pad] = pos;
        s_ends[pad] = level.GetGameTime() + Duration;
    }

    private static void Draw(WorldRenderContext context)
    {
        if (context.CameraEntity is not LocalPlayer player || s_spots[player.UserIndex] is not { } pos)
            return;
        if (player.Level.GetGameTime() >= s_ends[player.UserIndex])
        {
            s_spots[player.UserIndex] = null;
            return;
        }

        BoxOutline.Draw(context,
            AABB.NewTemp(pos.X, pos.Y, pos.Z, pos.X + 1.0, pos.Y + 1.0, pos.Z + 1.0), Colour, Width);
    }
}
