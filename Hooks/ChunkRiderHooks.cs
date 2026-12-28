using Arc;
using ArcCreate.Contraptions.Riding;
using ConsolesForever.Levels.Chunks;

namespace ArcCreate.Hooks;

[Mixin(typeof(LevelChunk))]
public static class ChunkRiderHooks
{
    [Inject("Load(bool)", At.Return)]
    public static void Finish(LevelChunk self, bool blockEntitiesOnly, ref CallbackInfo ci)
    {
        if (!self.Level.IsClientSide && !blockEntitiesOnly)
            LostRiders.Return(self);
    }
}
