using System;
using System.Collections.Generic;
using Arc.Api.Transfer;
using ConsolesForever.Core;

namespace ArcCreate.Fluids.Tanks;

internal sealed class TankAssembly
{
    private static readonly Direction[] s_searched = { Direction.West, Direction.Down, Direction.North };

    private readonly TankBlockEntity _start;
    private readonly Dictionary<BlockPos, TankBlockEntity> _controllers = new();

    internal TankAssembly(TankBlockEntity start)
    {
        _start = start;
    }

    internal void Join()
    {
        List<(int Size, TankBlockEntity Tank)> candidates = FindCandidates();
        var visited = new HashSet<BlockPos>();
        foreach ((int _, TankBlockEntity tank) in candidates)
            if (visited.Add(tank.Pos))
                Grow(tank);
        if (_start.IsController && _start.Size == 1)
            _start.Arrange();
    }

    internal static void Split(TankBlockEntity part) => Split(part, null);

    private List<(int Size, TankBlockEntity Tank)> FindCandidates()
    {
        var candidates = new List<(int Size, TankBlockEntity Tank)>();
        var visited = new HashSet<BlockPos> { _start.Pos };
        var frontier = new Queue<TankBlockEntity>();
        frontier.Enqueue(_start);
        while (frontier.Count > 0)
        {
            TankBlockEntity part = frontier.Dequeue();
            (int width, int height) = FindBest(part);
            if (width * width * height > 1)
                AddCandidate(candidates, width * width * height, part);
            foreach (Direction direction in s_searched)
            {
                BlockPos next = part.Pos.Relative(direction);
                if (next.X > _start.Pos.X - TankBlockEntity.MaxWidth &&
                    next.Z > _start.Pos.Z - TankBlockEntity.MaxWidth && visited.Add(next) &&
                    _start.PartAt(next) is { } found)
                    frontier.Enqueue(found);
            }
        }

        return candidates;
    }

    private static void AddCandidate(List<(int Size, TankBlockEntity Tank)> candidates, int size, TankBlockEntity tank)
    {
        int index = candidates.Count;
        while (index > 0 && candidates[index - 1].Size < size)
            index--;
        candidates.Insert(index, (size, tank));
    }

    private (int Width, int Height) FindBest(TankBlockEntity tank)
    {
        (int Width, int Height) best = (0, 0);
        if (!tank.IsController)
            return best;
        for (int width = 1; width <= TankBlockEntity.MaxWidth; width++)
        {
            int height = FindHeight(tank, width);
            if (width * width * height >= best.Width * best.Width * best.Height)
                best = (width, height);
        }

        return best;
    }

    private int FindHeight(TankBlockEntity tank, int width)
    {
        FluidVariant fluid = FluidVariant.Blank;
        for (int y = 0; y < TankBlockEntity.MaxHeight; y++)
            for (int x = 0; x < width; x++)
                for (int z = 0; z < width; z++)
                {
                    TankBlockEntity other = ControllerAt(tank.Pos.Offset(x, y, z));
                    if (other == null || !HasRoomFor(tank, width, other))
                        return y;
                    if (other.Cell.IsEmpty)
                        continue;
                    if (fluid.IsBlank)
                        fluid = other.Cell.Resource;
                    else if (!fluid.Equals(other.Cell.Resource))
                        return y;
                }

        return TankBlockEntity.MaxHeight;
    }

    private static bool HasRoomFor(TankBlockEntity tank, int width, TankBlockEntity other)
    {
        if (other.Width > width || other.Width == width && other.Height == TankBlockEntity.MaxHeight)
            return false;
        return other.Pos.X >= tank.Pos.X && other.Pos.Z >= tank.Pos.Z &&
               other.Pos.X + other.Width <= tank.Pos.X + width && other.Pos.Z + other.Width <= tank.Pos.Z + width;
    }

    private TankBlockEntity ControllerAt(BlockPos pos)
    {
        if (_controllers.TryGetValue(pos, out TankBlockEntity controller))
            return controller;
        controller = _start.PartAt(pos)?.Controller;
        _controllers.Add(pos, controller);
        return controller;
    }

    private void Grow(TankBlockEntity tank)
    {
        (int width, int height) = FindBest(tank);
        if (width == 0 || width == tank.Width && height == tank.Height)
            return;
        Split(tank, _controllers);
        tank.Reshape(width, height);
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                for (int z = 0; z < width; z++)
                {
                    BlockPos pos = tank.Pos.Offset(x, y, z);
                    _controllers[pos] = tank;
                    if (_start.PartAt(pos) is not { } part || part == tank)
                        continue;
                    Split(part, _controllers);
                    part.Attach(tank);
                    _controllers[pos] = tank;
                }

        tank.Settle();
        tank.Arrange();
    }

    private static void Split(TankBlockEntity part, Dictionary<BlockPos, TankBlockEntity> controllers)
    {
        if (part.Controller is not { Size: > 1 } controller)
            return;
        BlockPos origin = controller.Pos;
        int width = controller.Width;
        int height = controller.Height;
        FluidVariant fluid = controller.Cell.Resource;
        long left = controller.Cell.Amount;
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                for (int z = 0; z < width; z++)
                {
                    BlockPos pos = origin.Offset(x, y, z);
                    if (controller.PartAt(pos) is not { } tank || !tank.ControllerPos.Equals(origin))
                        continue;
                    long share = Math.Min(TankBlockEntity.BlockCapacity, left);
                    left -= share;
                    tank.Detach(fluid, share);
                    if (controllers != null)
                        controllers[pos] = tank;
                }
    }
}
