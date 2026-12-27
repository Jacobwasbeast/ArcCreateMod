using System;
using System.Collections.Generic;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Soundscapes;

internal static class SoundscapeMixer
{
    internal const double Range = 16.0;
    private const float NormalPitch = 0.9f;

    private static readonly Dictionary<MachineNoise, (Soundscape Low, Soundscape Normal)> s_scapes = new();
    private static int s_ticks;

    internal static void Start()
    {
        foreach (MachineNoise noise in MachineNoise.All)
            s_scapes.Add(noise, (new Soundscape(noise), new Soundscape(noise)));
        MachineNoise.Heard += Add;
    }

    internal static void Tick(Minecraft game)
    {
        if (game.AppPaused)
            return;
        s_ticks++;
        foreach ((Soundscape low, Soundscape normal) in s_scapes.Values)
        {
            low.Tick(s_ticks);
            normal.Tick(s_ticks);
        }
    }

    internal static double FindDistance(Level level, double x, double y, double z)
    {
        double nearest = double.MaxValue;
        foreach (LocalPlayer player in Minecraft.GetInstance().LocalPlayers)
            if (player != null && player.Level == level)
                nearest = Math.Min(nearest, player.DistanceToSqr(x, y, z));
        return Math.Sqrt(nearest);
    }

    private static void Add(MachineNoise noise, BlockEntity source, float pitch)
    {
        BlockPos pos = source.Pos;
        if (FindDistance(source.Level, pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5) >= Range)
            return;
        (Soundscape low, Soundscape normal) = s_scapes[noise];
        (pitch < NormalPitch ? low : normal).Add(source.Level, pos, pitch);
    }
}
