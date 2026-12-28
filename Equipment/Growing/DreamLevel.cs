using System.Collections.Generic;
using ArcCreate.Worlds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Equipment.Growing;

internal sealed class DreamLevel : ImaginaryLevel
{
    internal const int GroundLevel = 10;

    private readonly Dictionary<BlockPos, BlockState> _grown = new();
    private readonly BlockState _soil;

    internal DreamLevel(Level real, BlockState soil) : base(real)
    {
        _soil = soil;
    }

    internal Dictionary<BlockPos, BlockState> Grown => _grown;

    public override bool HasChunk(int chunkX, int chunkZ, bool allowEmpty) => false;

    public override BlockEntity GetBlockEntity(BlockPos pos) => null;

    public override bool IsAllEmpty() => false;

    public override bool SetBlock(BlockPos pos, BlockState state, int flags, bool forceUpdate)
    {
        if (state.GetBlock() != Blocks.Podzol)
            _grown[pos] = state;
        return true;
    }

    protected override BlockState StateAt(BlockPos pos)
    {
        if (pos.Y < GroundLevel)
            return _soil;
        return _grown.TryGetValue(pos, out BlockState state) ? state : Blocks.Air.DefaultBlockState;
    }
}
