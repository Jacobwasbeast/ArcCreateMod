using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Decoration.Bells;

internal static class SoulPulses
{
    private const int HeldDistance = 3;
    private const int HeldInterval = 8;

    private static readonly List<SoulPulse> s_pulses = new();
    private static readonly HashSet<BlockPos> s_occupied = new();

    internal static bool IsDark(Level level, BlockPos pos) => level.GetBrightness(LightLayerVariety.Block, pos) < 1;

    internal static void Add(Level level, BlockPos pos, int distance)
    {
        s_pulses.Add(new SoulPulse(level, pos, distance));
    }

    internal static void Tick(Level level)
    {
        if (level.GetGameTime() % HeldInterval == 0)
            foreach (Player player in level.Players)
                if (!player.IsSpectator() && IsHolding(player))
                    Add(level, new BlockPos(player), HeldDistance);
        for (int i = s_pulses.Count - 1; i >= 0; i--)
        {
            SoulPulse pulse = s_pulses[i];
            if (pulse.Level != level)
                continue;
            pulse.Tick(s_occupied);
            if (!pulse.IsFinished)
                continue;
            foreach (BlockPos pos in pulse.Shown)
                s_occupied.Remove(pos);
            s_pulses.RemoveAt(i);
        }
    }

    internal static void Clear()
    {
        s_pulses.Clear();
        s_occupied.Clear();
    }

    private static bool IsHolding(Player player)
    {
        return IsHaunted(player.GetMainHandItem()) || IsHaunted(player.GetOffhandItem());
    }

    private static bool IsHaunted(ItemInstance stack) => stack.GetItem() is BlockItem { Block: HauntedBellBlock };
}
