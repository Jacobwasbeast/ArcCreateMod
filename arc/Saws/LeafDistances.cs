using System.Collections.Generic;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Saws;

internal sealed class LeafDistances
{
    private const int Furthest = 7;
    private const int SearchReach = Furthest * 2;

    private readonly Dictionary<BlockPos, int> _distances = new();

    internal static LeafDistances Measure(Level level, List<BlockPos> logs)
    {
        var distances = new LeafDistances();
        var frontier = new Queue<BlockPos>();
        foreach (BlockPos log in FindSupports(level, logs))
        {
            distances._distances[log] = 0;
            frontier.Enqueue(log);
        }

        while (frontier.TryDequeue(out BlockPos pos))
        {
            int distance = distances._distances[pos] + 1;
            if (distance >= Furthest)
                continue;
            foreach (Direction side in Direction.Values)
            {
                BlockPos next = pos.Relative(side);
                if (distances._distances.ContainsKey(next) || !SawRules.IsLeaf(level.GetBlockState(next)))
                    continue;
                distances._distances[next] = distance;
                frontier.Enqueue(next);
            }
        }

        return distances;
    }

    internal int Get(BlockPos pos) => _distances.GetValueOrDefault(pos, Furthest);

    private static HashSet<BlockPos> FindSupports(Level level, List<BlockPos> logs)
    {
        var supports = new HashSet<BlockPos>(logs);
        var visited = new HashSet<BlockPos>(logs);
        var ring = new List<BlockPos>(logs);
        for (int step = 0; step < SearchReach && ring.Count != 0; step++)
        {
            var next = new List<BlockPos>();
            foreach (BlockPos pos in ring)
            foreach (Direction side in Direction.Values)
            {
                BlockPos beside = pos.Relative(side);
                if (!visited.Add(beside))
                    continue;
                BlockState state = level.GetBlockState(beside);
                if (SawRules.IsLeaf(state))
                    next.Add(beside);
                else if (SawRules.IsLog(state))
                    supports.Add(beside);
            }

            ring = next;
        }

        return supports;
    }
}
