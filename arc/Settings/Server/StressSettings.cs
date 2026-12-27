using System.Collections.Generic;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Core;

namespace ArcCreate.Settings.Server;

internal static class StressSettings
{
    private const float Most = 1048576.0f;

    internal static List<IServerSetting> FindAll()
    {
        var found = new List<IServerSetting>();
        foreach (Block block in Block.BlockRegistry.BlocksById)
        {
            if (block is not KineticBlock kinetic)
                continue;
            ResourceLocation id = Block.BlockRegistry.GetKey(block);
            if (id.NameSpace != CreateMod.Id)
                continue;
            if (kinetic.StressImpact > 0.0f)
                found.Add(new ServerAmount("stress.impact." + id.Path, kinetic.StressImpact, 0.0f, Most,
                    value => kinetic.StressImpact = value));
            if (kinetic.StressCapacity > 0.0f)
                found.Add(new ServerAmount("stress.capacity." + id.Path, kinetic.StressCapacity, 0.0f, Most,
                    value => kinetic.StressCapacity = value));
        }

        return found;
    }
}
