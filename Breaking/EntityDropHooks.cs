using Arc;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Breaking;

[Mixin(typeof(Entity))]
public static class EntityDropHooks
{
    [WrapCall("SpawnAtLocation(ItemInstance,float)", "Level::AddEntity", ExpectedMatches = 1)]
    public static bool Dropping(Level level, ref Entity entity, ref bool result)
    {
        if (level.IsClientSide || BlockDrops.Caught == null || entity is not ItemEntity dropped)
            return true;
        BlockDrops.Caught.Add(dropped.GetItem());
        return false;
    }
}
