using System;
using System.Collections.Generic;
using Arc.Api.BlockEntities;
using Arc.Api.Client.Event.Lifecycle;
using ArcCreate.Schematics.Printing;
using ArcCreate.Worlds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Biomes;
using ConsolesForever.Levels.Chunks;

namespace ArcCreate.Ponder.Levels;

internal sealed class SceneLevel : ImaginaryLevel
{
    internal const int FullLight = 15;
    private const int BlockLightShift = 4;
    private const int SkyLightShift = 20;

    private readonly SceneWorld _world;
    private readonly Dictionary<BlockPos, BlockEntity> _entities = new();

    internal SceneLevel(Level real, SceneWorld world, bool isClientSide) : base(real, isClientSide)
    {
        _world = world;
        ChunkSource = new SceneChunks(this, world.Entities);
    }

    internal HashSet<BlockPos> Shown { get; set; }
    internal bool IsRecording { get; set; }
    internal int Light { get; set; } = FullLight;
    internal Dictionary<BlockPos, BlockEntity> Machines => _entities;

    internal void Refresh(BlockPos pos, Block before)
    {
        BlockState state = _world.GetBlock(pos);
        if (_entities.TryGetValue(pos, out BlockEntity entity))
        {
            if (before == state.GetBlock() || CanStay(entity, before, state.GetBlock()))
            {
                entity.ClearCache();
                return;
            }

            Drop(entity);
            _entities.Remove(pos);
        }

        if (MakeBlockEntity(state, pos) is { } made)
            _entities.Add(pos, made);
    }

    internal void Forget()
    {
        foreach (BlockEntity entity in _entities.Values)
            Drop(entity);
        _entities.Clear();
    }

    internal void Share(IBlockEntityClientSerializable entity) => _world.Share((BlockEntity)entity, entity);

    protected override BlockState StateAt(BlockPos pos)
    {
        return Shown == null || Shown.Contains(pos) ? _world.GetBlock(pos) : Blocks.Air.DefaultBlockState;
    }

    private void Drop(BlockEntity entity)
    {
        entity.SetRemoved();
        if (IsClientSide)
            ClientBlockEntityEvents.BlockEntityUnload.Invoker()(entity, this);
    }

    private static bool CanStay(BlockEntity entity, Block before, Block block)
    {
        return block is IEntityBlock && BlockData.IsOwn(block) && BlockData.IsOwn(before) &&
               CreateRegistry.Fits(entity, block);
    }

    public override BlockEntity GetBlockEntity(BlockPos pos)
    {
        return _entities.TryGetValue(pos, out BlockEntity entity) ? entity : null;
    }

    public override LevelChunk GetChunkIfHasChunk(int chunkX, int chunkZ, bool allowEmpty)
    {
        return ChunkSource.GetChunk(chunkX, chunkZ);
    }

    public override bool IsAllEmpty() => false;

    public override Biome GetBiome(BlockPos pos) => Biome.Plains;

    public override int GetLightColor(BlockPos pos, int lightValue, int cacheIndex)
    {
        int light = Math.Max(Light, lightValue);
        return IsRecording ? lightValue << BlockLightShift : light << BlockLightShift | light << SkyLightShift;
    }

    public override int GetBrightness(LightLayerVariety layer, BlockPos pos) => FullLight;

    public override float GetBrightness(BlockPos pos, int lightValue) => 1.0f;

    public override float GetBrightness(BlockPos pos) => 1.0f;

    public override bool SetBlock(BlockPos pos, BlockState state, int flags, bool forceUpdate)
    {
        return !IsClientSide && _world.SetBlock(pos, state);
    }

    public override void BlockEvent(BlockPos pos, Block block, int @event, int data)
    {
        if (!IsClientSide)
            _world.TriggerEvent(pos, @event, data);
    }

    public override bool AddEntity(Entity entity)
    {
        _world.AddEntity(entity);
        return true;
    }
}
