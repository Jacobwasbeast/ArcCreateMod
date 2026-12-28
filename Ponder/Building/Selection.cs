using System;
using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Building;

internal sealed class Selection
{
    private readonly HashSet<BlockPos> _blocks;

    private Selection(HashSet<BlockPos> blocks, bool isBox)
    {
        _blocks = blocks;
        IsBox = isBox;
        foreach (BlockPos pos in blocks)
        {
            var cell = new BoundingBox(pos.X, pos.Y, pos.Z, pos.X, pos.Y, pos.Z);
            if (Bounds == null)
                Bounds = cell;
            else
                Bounds.Expand(cell);
        }

        Bounds ??= new BoundingBox(0, 0, 0, 0, 0, 0);
    }

    internal static Selection Nothing { get; } = new(new HashSet<BlockPos>(), true);

    internal HashSet<BlockPos> Blocks => _blocks;
    internal BoundingBox Bounds { get; }
    internal bool IsBox { get; }
    internal bool IsEmpty => _blocks.Count == 0;

    internal Vector3d Centre => new((Bounds.X0 + Bounds.X1 + 1) / 2.0, (Bounds.Y0 + Bounds.Y1 + 1) / 2.0,
        (Bounds.Z0 + Bounds.Z1 + 1) / 2.0);

    internal static Selection At(BlockPos pos) => new(new HashSet<BlockPos> { pos }, true);

    internal static Selection Between(BlockPos first, BlockPos second)
    {
        var blocks = new HashSet<BlockPos>();
        for (int x = Math.Min(first.X, second.X); x <= Math.Max(first.X, second.X); x++)
            for (int y = Math.Min(first.Y, second.Y); y <= Math.Max(first.Y, second.Y); y++)
                for (int z = Math.Min(first.Z, second.Z); z <= Math.Max(first.Z, second.Z); z++)
                    blocks.Add(new BlockPos(x, y, z));
        return new Selection(blocks, true);
    }

    internal bool Contains(BlockPos pos) => _blocks.Contains(pos);

    internal Selection Add(Selection other)
    {
        if (IsEmpty)
            return other;
        var blocks = new HashSet<BlockPos>(_blocks);
        blocks.UnionWith(other._blocks);
        return new Selection(blocks, false);
    }

    internal Selection Subtract(Selection other)
    {
        var blocks = new HashSet<BlockPos>(_blocks);
        blocks.ExceptWith(other._blocks);
        return new Selection(blocks, false);
    }
}
