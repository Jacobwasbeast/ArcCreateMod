using System;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;

namespace ArcCreate.Turntables;

internal static class TurntableView
{
    private const float DegreesPerTick = 1.0f / 3.0f;
    private const double SteadyRadius = 0.25;
    private const double Edge = 0.5;
    private const double Top = 0.1;

    internal static void Tick(Minecraft game)
    {
        if (game.AppPaused)
            return;
        foreach (LocalPlayer player in game.LocalPlayers)
            if (player is { OnGround: true })
                Turn(player);
    }

    private static void Turn(LocalPlayer player)
    {
        var pos = new BlockPos(player.X, player.Y - Top, player.Z);
        if (player.Level?.GetBlockEntity(pos) is not TurntableBlockEntity { Speed: not 0.0f } table)
            return;
        double x = player.X - (pos.X + 0.5);
        double y = player.Y - (pos.Y + 0.5);
        double z = player.Z - (pos.Z + 0.5);
        double distance = Math.Sqrt(x * x + y * y + z * z);
        float turn = table.Speed * DegreesPerTick;
        if (distance > SteadyRadius)
            turn *= (float)Math.Clamp((Edge - distance) * 2.0, 0.0, 1.0);
        player.YRot -= turn;
        player.YBodyRot -= turn;
    }
}
