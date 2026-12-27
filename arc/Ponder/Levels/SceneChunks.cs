using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Biomes;
using ConsolesForever.Levels.Chunks;

namespace ArcCreate.Ponder.Levels;

internal sealed class SceneChunks : ChunkSource
{
    private const int ChunkShift = 4;

    private readonly Level _level;
    private readonly List<Entity> _entities;
    private readonly Dictionary<(int X, int Z), SceneChunk> _chunks = new();

    internal SceneChunks(Level level, List<Entity> entities)
    {
        _level = level;
        _entities = entities;
    }

    public override LevelChunk GetChunk(int chunkX, int chunkZ)
    {
        if (_chunks.TryGetValue((chunkX, chunkZ), out SceneChunk chunk))
            return chunk;
        chunk = new SceneChunk(_level, _entities, chunkX, chunkZ);
        _chunks.Add((chunkX, chunkZ), chunk);
        return chunk;
    }

    public override LevelChunk GetChunkAt(BlockPos pos) => GetChunk(pos.X >> ChunkShift, pos.Z >> ChunkShift);

    public override LevelChunk GetChunkIfLoaded(int chunkX, int chunkZ) => GetChunk(chunkX, chunkZ);

    public override LevelChunk GetChunkIfHasChunk(int chunkX, int chunkZ) => GetChunk(chunkX, chunkZ);

    public override LevelChunk GetOrCreateChunk(int chunkX, int chunkZ, bool allowEmpty) => GetChunk(chunkX, chunkZ);

    public override LevelChunk Create(int chunkX, int chunkZ) => GetChunk(chunkX, chunkZ);

    public override bool HasChunk(int chunkX, int chunkZ) => true;

    public override bool Tick() => false;

    public override string GatherStats() => "";

    public override int GetLoadedChunksCount() => _chunks.Count;

    public override int GetLoadedChunks() => _chunks.Count;

    public override bool Save(bool force, IProgressListener progressListener) => true;

    public override bool ShouldSave() => false;

    public override List<MobSpawnerData> GetMobsAt(MobCategory category, BlockPos pos) => new();

    public override BlockPos? FindNearestMapFeature(Level level, string feature, BlockPos pos, bool takeBlock) => null;

    public override void RecreateLogicStructuresForChunk(LevelChunk chunk, int chunkX, int chunkZ)
    {
    }
}
