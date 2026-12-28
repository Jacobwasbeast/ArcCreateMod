using System;
using System.Collections.Generic;
using ConsolesForever.Core;

namespace ArcCreate.Multiblocks;

internal sealed class MultiblockRepair
{
    private readonly MultiblockEntity _controller;
    private readonly DirectionAxis _axis;

    internal MultiblockRepair(MultiblockEntity controller)
    {
        _controller = controller;
        _axis = controller.MainAxis;
    }

    internal bool Run()
    {
        if (!IsLoaded())
            return false;
        if (IsWhole(_controller.Pos))
            return true;
        List<MultiblockEntity> parts = FindParts();
        BlockPos corner = FindCorner(parts);
        if (parts.Count == _controller.Size && IsWhole(corner))
            _controller.HandOver(parts, _controller.PartAt(corner));
        else
            _controller.Disband(parts);
        return true;
    }

    private bool IsLoaded()
    {
        int reach = Math.Max(_controller.Width, _controller.Length);
        BlockPos pos = _controller.Pos;
        return _controller.Level.HasChunksAt(pos.Offset(-reach, -reach, -reach), pos.Offset(reach, reach, reach));
    }

    private bool IsWhole(BlockPos corner)
    {
        for (int along = 0; along < _controller.Length; along++)
            for (int first = 0; first < _controller.Width; first++)
                for (int second = 0; second < _controller.Width; second++)
                    if (!IsPart(MultiblockEntity.Locate(corner, _axis, along, first, second)))
                        return false;
        return true;
    }

    private bool IsPart(BlockPos pos)
    {
        return _controller.PartAt(pos) is { } part && part.ControllerPos.Equals(_controller.Pos);
    }

    private List<MultiblockEntity> FindParts()
    {
        var parts = new List<MultiblockEntity> { _controller };
        var visited = new HashSet<BlockPos> { _controller.Pos };
        for (int i = 0; i < parts.Count; i++)
            foreach (Direction side in Direction.Values)
            {
                BlockPos next = parts[i].Pos.Relative(side);
                if (IsPart(next) && visited.Add(next))
                    parts.Add(_controller.PartAt(next));
            }

        return parts;
    }

    private static BlockPos FindCorner(List<MultiblockEntity> parts)
    {
        BlockPos corner = parts[0].Pos;
        foreach (MultiblockEntity part in parts)
            corner = new BlockPos(Math.Min(corner.X, part.Pos.X), Math.Min(corner.Y, part.Pos.Y),
                Math.Min(corner.Z, part.Pos.Z));
        return corner;
    }
}
