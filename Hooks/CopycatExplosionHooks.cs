using Arc;
using ArcCreate.Decoration.Copycats;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Hooks;

[Mixin(typeof(Explosion))]
public static class CopycatExplosionHooks
{
    [Redirect("Explode", "LevelSource::GetBlock")]
    public static Block ResistLikeMaterial(LevelSource level, BlockPos pos) => CopycatMaterials.FindBlock(level, pos);
}
