using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Biomes;
using ConsolesForever.Levels.Chunks;
using ConsolesForever.Scoreboards;

namespace ArcCreate.Worlds;

internal abstract class ImaginaryLevel : Level
{
    protected ImaginaryLevel(Level real) : this(real, real.IsClientSide)
    {
    }

    protected ImaginaryLevel(Level real, bool isClientSide) : base(null, real.LevelData, real.Dimension, isClientSide)
    {
        Real = real;
    }

    protected Level Real { get; }

    protected abstract BlockState StateAt(BlockPos pos);

    internal BlockEntity MakeBlockEntity(BlockState state, BlockPos pos)
    {
        Block block = state.GetBlock();
        if (block is not IEntityBlock holder ||
            holder.NewBlockEntity(Real, block.ConvertBlockStateToLegacyData(state)) is not { } entity)
            return null;
        entity.SetLevel(this);
        entity.SetPosition(pos);
        return entity;
    }

    private BlockState StateAt(int x, int y, int z) => StateAt(new BlockPos(x, y, z));

    private static ushort ElementOf(BlockState state) => (ushort)Block.GetStateId(state);

    public override ChunkSource CreateChunkSource() => null;

    public override bool HasChunk(int chunkX, int chunkZ, bool allowEmpty) => true;

    public override LevelChunk GetChunkIfHasChunk(int chunkX, int chunkZ, bool allowEmpty) => null;

    public override int GetChunkPollRange() => 0;

    public override Scoreboard GetScoreboard() => Real.GetScoreboard();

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

    public override BiomeSource GetBiomeSource() => Real.GetBiomeSource();

    public override bool SetExtraBlock(BlockPos pos, BlockState state, int flags, bool forceUpdate) => false;
}
