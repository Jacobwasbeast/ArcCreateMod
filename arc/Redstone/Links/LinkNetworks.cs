using System;
using System.Collections.Generic;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks;
using ConsolesForever.Levels;

namespace ArcCreate.Redstone.Links;

internal static class LinkNetworks
{

    private static readonly Dictionary<Level, Dictionary<FrequencyPair, List<ILinked>>> s_levels = new();

    internal static void Add(Level level, ILinked link)
    {
        if (!s_levels.TryGetValue(level, out Dictionary<FrequencyPair, List<ILinked>> networks))
        {
            networks = new Dictionary<FrequencyPair, List<ILinked>>();
            s_levels.Add(level, networks);
        }

        if (!networks.TryGetValue(link.Frequencies, out List<ILinked> network))
        {
            network = new List<ILinked>();
            networks.Add(link.Frequencies, network);
        }

        if (!network.Contains(link))
            network.Add(link);
        Update(network, link);
    }

    internal static void Remove(Level level, ILinked link)
    {
        if (!s_levels.TryGetValue(level, out Dictionary<FrequencyPair, List<ILinked>> networks) ||
            !networks.TryGetValue(link.Frequencies, out List<ILinked> network) || !network.Remove(link))
            return;
        if (network.Count == 0)
            networks.Remove(link.Frequencies);
        else
            Update(network, link);
    }

    internal static void Update(Level level, ILinked link)
    {
        if (s_levels.TryGetValue(level, out Dictionary<FrequencyPair, List<ILinked>> networks) &&
            networks.TryGetValue(link.Frequencies, out List<ILinked> network))
            Update(network, link);
    }

    internal static bool HasReceiver(Level level, FrequencyPair frequencies)
    {
        if (!s_levels.TryGetValue(level, out Dictionary<FrequencyPair, List<ILinked>> networks) ||
            !networks.TryGetValue(frequencies, out List<ILinked> network))
            return false;
        foreach (ILinked link in network)
            if (link.IsListening && link.IsAlive)
                return true;
        return false;
    }

    internal static bool IsPowered(FrequencyPair frequencies)
    {
        foreach (Dictionary<FrequencyPair, List<ILinked>> networks in s_levels.Values)
            if (networks.TryGetValue(frequencies, out List<ILinked> network) && IsPowered(network))
                return true;
        return false;
    }

    internal static void Forget(Level level) => s_levels.Remove(level);

    internal static void Clear() => s_levels.Clear();

    private static bool IsPowered(List<ILinked> network)
    {
        for (int i = 0; i < network.Count; i++)
            if (network[i].IsAlive && network[i].SentPower > 0)
                return true;
        return false;
    }

    private static void Update(List<ILinked> network, ILinked link)
    {
        int power = 0;
        for (int i = network.Count - 1; i >= 0; i--)
        {
            if (!network[i].IsAlive)
                network.RemoveAt(i);
            else if (power < Block.SignalMax && IsInRange(link, network[i]))
                power = Math.Max(network[i].SentPower, power);
        }

        foreach (ILinked other in network)
            if (other.IsListening && IsInRange(link, other))
                other.Receive(power);
    }

    private static bool IsInRange(ILinked from, ILinked to)
    {
        double range = LogisticsSettings.LinkRange.Value;
        return from == to || from.Location.DistSqr(to.Location) < range * range;
    }
}
