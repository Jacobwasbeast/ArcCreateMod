using Arc.Api.BlockEntities;
using ArcCreate.Ponder.Levels;
using ConsolesForever.Blocks.BlockEntities;

namespace ArcCreate;

internal static class BlockEntitySync
{
    internal static void Sync(this IBlockEntityClientSerializable entity)
    {
        if (((BlockEntity)entity).Level is SceneLevel level)
            level.Share(entity);
        else
            BlockEntityClientSerializableExtensions.Sync(entity);
    }
}
