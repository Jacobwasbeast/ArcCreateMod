using System;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rollers;

internal readonly struct RoadFiller
{
    private const int Deepest = 12;

    private readonly ActorContext _context;
    private readonly PaveMaterial _material;
    private readonly RollerMode _mode;

    internal RoadFiller(ActorContext context)
    {
        _context = context;
        _material = new PaveMaterial(context.Block.Data);
        _mode = RollerBlockEntity.GetMode(context.Block.Data);
        LowestCleared = _mode != RollerMode.TunnelPave ? int.MaxValue :
            !_material.IsMissing && _material.IsStocked(context) ? 0 : 1;
    }

    internal int LowestCleared { get; }

    internal static bool IsPortal(BlockState state)
    {
        Block block = state.GetBlock();
        return block == Blocks.NetherPortal || block == Blocks.EndPortal || block == Blocks.EndGateway;
    }

    internal bool IsPart(BlockState state, int height)
    {
        return height == 0 && _material.IsMadeOf(state) || height == 1 && _material.IsSlab(state);
    }

    internal bool Fill(BlockPos pos)
    {
        if (_material.IsMissing)
            return false;
        int deepest = _mode == RollerMode.TunnelPave ? 0 : Deepest;
        for (int depth = 0; depth <= deepest; depth++)
        {
            int radius = _mode == RollerMode.WideFill ? (depth + 1) / 2 : 0;
            FillResult result = FillLayer(pos.Below(depth), radius);
            if (result == FillResult.Placed && !_material.Falls)
                return true;
            if (result == FillResult.Blocked && depth > 0)
                return false;
        }

        return false;
    }

    private FillResult FillLayer(BlockPos centre, int radius)
    {
        var best = FillResult.Blocked;
        for (int x = -radius; x <= radius; x++)
        {
            int reach = radius - Math.Abs(x);
            for (int z = -reach; z <= reach; z++)
            {
                FillResult result = Fill(centre.X + x, centre.Y, centre.Z + z);
                if (result > best)
                    best = result;
            }
        }

        return best;
    }

    private FillResult Fill(int x, int y, int z)
    {
        Level level = _context.Level;
        var pos = new BlockPos(x, y, z);
        if (!level.HasChunkAt(pos))
            return FillResult.Blocked;
        BlockState existing = level.GetBlockState(pos);
        if (_material.IsMadeOf(existing))
            return FillResult.Filled;
        if (existing.GetBlock() is not LeafBlock && !existing.GetMaterial().IsReplaceable() &&
            (IsPortal(existing) || Collision.Exists(level, pos)) || !_material.TakeOne(_context))
            return FillResult.Blocked;
        level.SetBlock(pos, _material.State, Block.UpdateAll, false);
        return FillResult.Placed;
    }
}
