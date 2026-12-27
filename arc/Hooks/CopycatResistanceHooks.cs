using Arc;
using ArcCreate.Decoration.Copycats;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Hooks;

[Mixin(typeof(Entity))]
public static class CopycatResistanceHooks
{
    [Redirect(nameof(Entity.GetBlockExplosionResistance), "LevelSource::GetBlock")]
    public static Block ResistLikeMaterial(LevelSource level, BlockPos pos) => CopycatMaterials.FindBlock(level, pos);
}
