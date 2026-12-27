using System.Collections.Generic;
using ConsolesForever.Blocks;

namespace ArcCreate.Fluids.Spouts;

public static class SpoutTargets
{
    private static readonly Dictionary<Block, ISpoutTarget> s_targets = new();

    public static void Register(Block block, ISpoutTarget target) => s_targets.Add(block, target);

    internal static ISpoutTarget Find(Block block) => s_targets.GetValueOrDefault(block);

    internal static void RegisterDefaults()
    {
        Register(Blocks.Farmland, new FarmlandSpoutTarget());
        Register(Blocks.Cauldron, new CauldronSpoutTarget());
    }
}
