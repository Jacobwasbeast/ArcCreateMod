using System.Collections.Generic;
using ConsolesForever.Levels;

namespace ArcCreate.Kinetics;

internal static class KineticNetworks
{
    private static readonly Dictionary<Level, Dictionary<long, KineticNetwork>> s_levels = new();

    internal static KineticNetwork GetOrCreate(Level level, long id)
    {
        if (!s_levels.TryGetValue(level, out Dictionary<long, KineticNetwork> networks))
        {
            networks = new Dictionary<long, KineticNetwork>();
            s_levels.Add(level, networks);
        }

        if (!networks.TryGetValue(id, out KineticNetwork network))
        {
            network = new KineticNetwork(level, id);
            networks.Add(id, network);
        }

        return network;
    }

    internal static void Drop(KineticNetwork network)
    {
        if (s_levels.TryGetValue(network.Level, out Dictionary<long, KineticNetwork> networks))
            networks.Remove(network.Id);
    }

    internal static void Refresh()
    {
        foreach (Dictionary<long, KineticNetwork> networks in s_levels.Values)
            foreach (KineticNetwork network in new List<KineticNetwork>(networks.Values))
                network.Refresh();
    }

    internal static void Forget(Level level) => s_levels.Remove(level);

    internal static void Clear() => s_levels.Clear();
}
