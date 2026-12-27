using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Levels.Biomes;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Chunks;
using ConsolesForever.Scoreboards;

namespace ArcCreate.Contraptions;

internal sealed class ContraptionLevel : Level
{
    private const int BlockLightShift = 4;

    private static readonly Dictionary<Level, ContraptionLevel> s_serverLevels = new();
    private static ContraptionLevel s_clientLevel;

    private readonly Level _real;
    private Contraption _contraption;

    private ContraptionLevel(Level real) : base(null, real.LevelData, real.Dimension, real.IsClientSide)
    {
        _real = real;
    }

    internal bool IsRecording { get; set; }

    internal Dictionary<BlockPos, BlockEntity> ShownEntities { get; set; }

    internal static ContraptionLevel Of(Level real)
    {
        if (real.IsClientSide)
        {
            if (s_clientLevel?._real != real)
                s_clientLevel = new ContraptionLevel(real);
            return s_clientLevel;
        }

        if (!s_serverLevels.TryGetValue(real, out ContraptionLevel level))
        {
            level = new ContraptionLevel(real);
            s_serverLevels.Add(real, level);
        }

        return level;
    }

    internal static void Forget(Level real) => s_serverLevels.Remove(real);

    internal static void ForgetClient() => s_clientLevel = null;

    internal void Show(Contraption contraption) => _contraption = contraption;

    private BlockState StateAt(BlockPos pos)
    {
        return _contraption.Blocks.TryGetValue(pos, out MovedBlock block)
            ? block.State
            : Blocks.Air.DefaultBlockState;
    }

    private BlockState StateAt(int x, int y, int z) => StateAt(new BlockPos(x, y, z));

    private static ushort ElementOf(BlockState state) => (ushort)Block.GetStateId(state);

    private BlockPos ToWorld(BlockPos pos)
    {
        return _contraption.Entity.ToWorld(Vector3d.CentreOf(pos), 1.0f).ToBlockPos();
    }

    public override ChunkSource CreateChunkSource() => null;

    public override bool HasChunk(int chunkX, int chunkZ, bool allowEmpty) => true;

    public override LevelChunk GetChunkIfHasChunk(int chunkX, int chunkZ, bool allowEmpty) => null;

    public override int GetChunkPollRange() => 0;

    public override Scoreboard GetScoreboard() => _real.GetScoreboard();

    public override BlockEntity GetBlockEntity(BlockPos pos)
    {
        return ShownEntities != null && ShownEntities.TryGetValue(pos, out BlockEntity entity) ? entity : null;
    }

    public override BlockState GetBlockState(BlockPos pos) => StateAt(pos);

    public override BlockState GetBlockState(EntityTickCache tickCache, BlockPos pos) => StateAt(pos);

    public override BlockState GetBlockState(LevelChunk chunk, EntityTickCache tickCache, BlockPos pos)
    {
        return StateAt(pos);
    }

    public override Block GetBlock(BlockPos pos) => StateAt(pos).GetBlock();

    public override int GetBlockId(int x, int y, int z) => Block.GetId(StateAt(x, y, z).GetBlock());

    public override int GetBlockId(EntityTickCache tickCache, int x, int y, int z) => GetBlockId(x, y, z);

    public override int GetBlockData(int x, int y, int z)
    {
        BlockState state = StateAt(x, y, z);
        return state.GetBlock().ConvertBlockStateToLegacyData(state);
    }

    public override ushort GetElement(int x, int y, int z) => ElementOf(StateAt(x, y, z));

    public override ushort GetElement(EntityTickCache tickCache, int x, int y, int z) => GetElement(x, y, z);

    public override ushort GetExtraElement(int x, int y, int z) => ElementOf(Blocks.Air.DefaultBlockState);

    public override void GetElementAndExtraElement(int x, int y, int z, out ushort element, out ushort extraElement)
    {
        element = GetElement(x, y, z);
        extraElement = GetExtraElement(x, y, z);
    }

    public override void GetBlockAndExtraBlockId(int x, int y, int z, out int blockId, out int extraBlockId)
    {
        blockId = GetBlockId(x, y, z);
        extraBlockId = 0;
    }

    public override void GetBlockAndExtraBlock(BlockPos pos, out Block block, out Block extraBlock)
    {
        block = GetBlock(pos);
        extraBlock = Blocks.Air;
    }

    public override int GetExtraBlockId(int x, int y, int z) => 0;

    public override int GetExtraBlockData(int x, int y, int z) => 0;

    public override Block GetExtraBlock(BlockPos pos) => Blocks.Air;

    public override BlockState GetExtraBlockState(BlockPos pos) => Blocks.Air.DefaultBlockState;

    public override Block GetLiquidBlock(BlockPos pos) => Blocks.Air;

    public override BlockState GetLiquidBlockState(BlockPos pos) => Blocks.Air.DefaultBlockState;

    public override bool IsEmptyBlock(BlockPos pos) => StateAt(pos).GetBlock() == Blocks.Air;

    public override bool IsEmptyWaterBlock(BlockPos pos) => IsEmptyBlock(pos);

    public override bool IsSolidRender(BlockPos pos)
    {
        BlockState state = StateAt(pos);
        return state.GetBlock().IsSolidRender(state);
    }

    public override int GetDirectSignal(BlockPos pos, Direction direction) => 0;

    public override bool IsAllEmpty() => _contraption.Blocks.Count == 0;

    public override Biome GetBiome(BlockPos pos) => _real.GetBiome(ToWorld(pos));

    public override BiomeSource GetBiomeSource() => _real.GetBiomeSource();

    public override int GetLightColor(BlockPos pos, int lightValue, int cacheIndex)
    {
        return IsRecording
            ? lightValue << BlockLightShift
            : _real.GetLightColor(ToWorld(pos), lightValue, -1);
    }

    public override int GetBrightness(LightLayerVariety layer, BlockPos pos)
    {
        return IsRecording ? 0 : _real.GetBrightness(layer, ToWorld(pos));
    }

    public override float GetBrightness(BlockPos pos, int lightValue)
    {
        return IsRecording ? 1.0f : _real.GetBrightness(ToWorld(pos), lightValue);
    }

    public override float GetBrightness(BlockPos pos) => GetBrightness(pos, 0);

    public override bool SetBlock(BlockPos pos, BlockState state, int flags, bool forceUpdate) => false;

    public override bool SetExtraBlock(BlockPos pos, BlockState state, int flags, bool forceUpdate) => false;
}
