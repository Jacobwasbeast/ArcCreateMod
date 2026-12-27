using System;
using System.Collections.Generic;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Kinetics;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rollers;

internal readonly struct RoadFiller
{
    private const int AboveSlab = 2;

    private readonly ActorContext _context;
    private readonly PaveMaterial _material;
    private readonly RollerMode _mode;
    private readonly int _lowestCleared;

    internal RoadFiller(ActorContext context)
    {
        _context = context;
        _material = new PaveMaterial(context.Block.Data);
        _mode = RollerBlockEntity.GetMode(context.Block.Data);
        _lowestCleared = !_material.IsMissing && _material.IsStocked(context) ? 0 : 1;
    }

    internal bool IsTunnelling => _mode == RollerMode.TunnelPave;

    internal static bool IsPortal(BlockState state)
    {
        Block block = state.GetBlock();
        return block == Blocks.NetherPortal || block == Blocks.EndPortal || block == Blocks.EndGateway;
    }

    internal bool IsPart(BlockState state, int height)
    {
        return height == 0 && _material.IsMadeOf(state) || height == 1 && _material.IsSlab(state);
    }

    internal int GetLowestCleared(RoadCell cell)
    {
        return cell.HasSlab && _lowestCleared == 1 &&
               _context.Level.GetBlockState(cell.Pos.Above()).GetBlock() is HalfSlabBlock
            ? AboveSlab
            : _lowestCleared;
    }

    internal bool Fill(List<RoadCell> road)
    {
        if (_material.IsMissing || road.Count == 0)
            return false;
        FillSlabs(road);
        int deepest = IsTunnelling ? 0 : ContraptionSettings.RollerDepth.Value;
        for (int depth = 0; depth <= deepest; depth++)
        {
            int radius = _mode == RollerMode.WideFill ? (depth + 1) / 2 : 0;
            var result = FillResult.Blocked;
            foreach (RoadCell cell in road)
                result = Better(result, FillLayer(cell.Pos.Below(depth), radius));
            if (result == FillResult.Placed && !_material.Falls)
                return true;
            if (result == FillResult.Blocked && depth > 0)
                return false;
        }

        return false;
    }

    private void FillSlabs(List<RoadCell> road)
    {
        if (_material.Slab is not { } slab)
            return;
        foreach (RoadCell cell in road)
            if (cell.HasSlab && _context.Level.GetBlockState(cell.Pos.Above()).GetBlock() != slab.GetBlock())
                Fill(cell.Pos.Above(), slab);
    }

    private FillResult FillLayer(BlockPos centre, int radius)
    {
        var best = FillResult.Blocked;
        for (int x = -radius; x <= radius; x++)
        {
            int reach = radius - Math.Abs(x);
            for (int z = -reach; z <= reach; z++)
            {
                var pos = new BlockPos(centre.X + x, centre.Y, centre.Z + z);
                best = Better(best, IsPaved(pos) ? FillResult.Filled : Fill(pos, _material.State));
            }
        }

        return best;
    }

    private bool IsPaved(BlockPos pos)
    {
        return _context.Level.HasChunkAt(pos) && _material.IsMadeOf(_context.Level.GetBlockState(pos));
    }

    private FillResult Fill(BlockPos pos, BlockState state)
    {
        Level level = _context.Level;
        if (!level.HasChunkAt(pos))
            return FillResult.Blocked;
        BlockState existing = level.GetBlockState(pos);
        if (existing.GetBlock() is not LeafBlock && !existing.GetMaterial().IsReplaceable() &&
            (IsPortal(existing) || Collision.Exists(level, pos)) || !_material.TakeOne(_context))
            return FillResult.Blocked;
        level.SetBlock(pos, state, Block.UpdateAll, false);
        return FillResult.Placed;
    }

    private static FillResult Better(FillResult first, FillResult second) => first > second ? first : second;
}
