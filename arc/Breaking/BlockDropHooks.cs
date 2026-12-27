using Arc;
using ConsolesForever.Blocks;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Breaking;

[Mixin(typeof(Block))]
public static class BlockDropHooks
{
    [WrapCall("PopResource", "Level::AddEntity", ExpectedMatches = 1)]
    public static bool Dropping(Level level, ref Entity entity, ref bool result)
    {
        if (BlockDrops.Caught == null || entity is not ItemEntity dropped)
            return true;
        BlockDrops.Caught.Add(dropped.GetItem());
        return false;
    }
}
