using System.Collections.Generic;
using ArcCreate.Advancements;
using ArcCreate.Inputs;
using ArcCreate.Redstone.Links;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Server.Players;

namespace ArcCreate.Redstone.Controllers;

internal static class ControllerSignals
{
    private static readonly Dictionary<Level, Dictionary<string, List<ControllerSignal>>> s_levels = new();
    private static readonly List<string> s_silent = new();

    internal static void Press(ServerPlayer player, ItemInstance controller, int buttons, bool isPressed)
    {
        List<ControllerSignal> signals = GetSignals(player.Level, player.GetUUID());
        ItemInstance[] items = LinkedControllerItem.ReadItems(controller);
        var location = new BlockPos(player);
        for (int button = 0; button < MoveButtons.Count; button++)
            if (MoveButtons.IsDown(buttons, button))
                Press(player, signals, location, LinkedControllerItem.GetFrequencies(items, button), isPressed);
    }

    internal static void Tick(Level level)
    {
        if (!s_levels.TryGetValue(level, out Dictionary<string, List<ControllerSignal>> players))
            return;
        foreach (KeyValuePair<string, List<ControllerSignal>> entry in players)
        {
            Tick(level, entry.Value);
            if (entry.Value.Count == 0)
                s_silent.Add(entry.Key);
        }

        foreach (string player in s_silent)
            players.Remove(player);
        s_silent.Clear();
    }

    internal static void Forget(Level level) => s_levels.Remove(level);

    internal static void Clear() => s_levels.Clear();

    private static void Press(ServerPlayer player, List<ControllerSignal> signals, BlockPos location,
        FrequencyPair frequencies, bool isPressed)
    {
        foreach (ControllerSignal signal in signals)
        {
            if (!signal.Frequencies.Equals(frequencies))
                continue;
            if (isPressed)
                signal.Hold(location);
            else
                signal.Release();
            return;
        }

        if (!isPressed)
            return;
        var added = new ControllerSignal(location, frequencies);
        LinkNetworks.Add(player.Level, added);
        signals.Add(added);
        if (LinkNetworks.HasReceiver(player.Level, frequencies))
            BrassAdvancements.LinkedController.AwardTo(player);
    }

    private static void Tick(Level level, List<ControllerSignal> signals)
    {
        for (int i = signals.Count - 1; i >= 0; i--)
        {
            ControllerSignal signal = signals[i];
            signal.Tick();
            if (signal.IsAlive)
                continue;
            LinkNetworks.Remove(level, signal);
            signals.RemoveAt(i);
        }
    }

    private static List<ControllerSignal> GetSignals(Level level, string player)
    {
        if (!s_levels.TryGetValue(level, out Dictionary<string, List<ControllerSignal>> players))
        {
            players = new Dictionary<string, List<ControllerSignal>>();
            s_levels.Add(level, players);
        }

        if (!players.TryGetValue(player, out List<ControllerSignal> signals))
        {
            signals = new List<ControllerSignal>();
            players.Add(player, signals);
        }

        return signals;
    }
}
