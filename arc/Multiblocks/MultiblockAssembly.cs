using System.Collections.Generic;
using ConsolesForever.Core;

namespace ArcCreate.Multiblocks;

internal sealed class MultiblockAssembly
{
    private static readonly Direction[] s_searched = { Direction.West, Direction.Down, Direction.North };

    private readonly MultiblockEntity _start;
    private readonly DirectionAxis _axis;
    private readonly Dictionary<BlockPos, MultiblockEntity> _controllers = new();

    internal MultiblockAssembly(MultiblockEntity start)
    {
        _start = start;
        _axis = start.MainAxis;
    }

    internal static void Split(MultiblockEntity part, DirectionAxis axis) => Split(part, axis, null);

    internal void Join()
    {
        List<(int Size, MultiblockEntity Part)> candidates = FindCandidates();
        var visited = new HashSet<BlockPos>();
        foreach ((int _, MultiblockEntity part) in candidates)
            if (visited.Add(part.Pos))
                Grow(part);
        if (_start.IsController && _start.Size == 1)
            _start.Arrange();
    }

    private List<(int Size, MultiblockEntity Part)> FindCandidates()
    {
        var candidates = new List<(int Size, MultiblockEntity Part)>();
        var visited = new HashSet<BlockPos> { _start.Pos };
        var frontier = new Queue<MultiblockEntity>();
        frontier.Enqueue(_start);
        while (frontier.Count > 0)
        {
            MultiblockEntity part = frontier.Dequeue();
            (int width, int length) = FindBest(part);
            if (width * width * length > 1)
                AddCandidate(candidates, width * width * length, part);
            foreach (Direction direction in s_searched)
            {
                BlockPos next = part.Pos.Relative(direction);
                if (IsInReach(next) && visited.Add(next) && _start.PartAt(next) is { } found)
                    frontier.Enqueue(found);
            }
        }

        return candidates;
    }

    private bool IsInReach(BlockPos pos)
    {
        BlockPos from = _start.Pos;
        return from.X - pos.X < GetReach(DirectionAxis.X) && from.Y - pos.Y < GetReach(DirectionAxis.Y) &&
               from.Z - pos.Z < GetReach(DirectionAxis.Z);
    }

    private int GetReach(DirectionAxis axis)
    {
        return axis == _axis ? _start.GetMaxLength(MultiblockEntity.MaxWidth) : MultiblockEntity.MaxWidth;
    }

    private static void AddCandidate(List<(int Size, MultiblockEntity Part)> candidates, int size,
        MultiblockEntity part)
    {
        int index = candidates.Count;
        while (index > 0 && candidates[index - 1].Size < size)
            index--;
        candidates.Insert(index, (size, part));
    }

    private (int Width, int Length) FindBest(MultiblockEntity part)
    {
        (int Width, int Length) best = (0, 0);
        if (!part.IsController || part.MainAxis != _axis)
            return best;
        for (int width = 1; width <= MultiblockEntity.MaxWidth; width++)
        {
            int length = FindLength(part, width);
            if (width * width * length >= best.Width * best.Width * best.Length)
                best = (width, length);
        }

        return best;
    }

    private int FindLength(MultiblockEntity origin, int width)
    {
        MultiblockEntity filled = origin;
        int most = origin.GetMaxLength(width);
        for (int along = 0; along < most; along++)
            for (int first = 0; first < width; first++)
                for (int second = 0; second < width; second++)
                {
                    BlockPos pos = MultiblockEntity.Locate(origin.Pos, _axis, along, first, second);
                    MultiblockEntity other = ControllerAt(pos);
                    if (other == null || !HasRoomFor(origin.Pos, width, most, other) || !filled.CanJoin(other))
                        return along;
                    if (other.HasContent)
                        filled = other;
                }

        return most;
    }

    private bool HasRoomFor(BlockPos origin, int width, int most, MultiblockEntity other)
    {
        if (other.Width > width || other.Width == width && other.Length == most || other.MainAxis != _axis)
            return false;
        int spare = width - other.Width;
        return IsWithin(DirectionAxis.X, other.Pos.X - origin.X, spare) &&
               IsWithin(DirectionAxis.Y, other.Pos.Y - origin.Y, spare) &&
               IsWithin(DirectionAxis.Z, other.Pos.Z - origin.Z, spare);
    }

    private bool IsWithin(DirectionAxis axis, int offset, int spare)
    {
        return axis == _axis || offset >= 0 && offset <= spare;
    }

    private MultiblockEntity ControllerAt(BlockPos pos)
    {
        if (_controllers.TryGetValue(pos, out MultiblockEntity controller))
            return controller;
        controller = _start.PartAt(pos)?.FindController();
        _controllers.Add(pos, controller);
        return controller;
    }

    private void Grow(MultiblockEntity origin)
    {
        (int width, int length) = FindBest(origin);
        if (width == 0 || width == origin.Width && length == origin.Length)
            return;
        Split(origin, _axis, _controllers);
        origin.Reshape(width, length);
        for (int along = 0; along < length; along++)
            for (int first = 0; first < width; first++)
                for (int second = 0; second < width; second++)
                {
                    BlockPos pos = MultiblockEntity.Locate(origin.Pos, _axis, along, first, second);
                    _controllers[pos] = origin;
                    if (_start.PartAt(pos) is not { } part || part == origin)
                        continue;
                    Split(part, _axis, _controllers);
                    part.Attach(origin);
                    _controllers[pos] = origin;
                }

        origin.Settle();
        origin.Arrange();
    }

    private static void Split(MultiblockEntity part, DirectionAxis axis,
        Dictionary<BlockPos, MultiblockEntity> controllers)
    {
        if (part.FindController() is not { Size: > 1 } controller)
            return;
        var parts = new List<MultiblockEntity>(controller.Size);
        for (int along = 0; along < controller.Length; along++)
            for (int first = 0; first < controller.Width; first++)
                for (int second = 0; second < controller.Width; second++)
                {
                    BlockPos pos = MultiblockEntity.Locate(controller.Pos, axis, along, first, second);
                    if (controller.PartAt(pos) is not { } found || !found.ControllerPos.Equals(controller.Pos))
                        continue;
                    parts.Add(found);
                    if (controllers != null)
                        controllers[pos] = found;
                }

        controller.Disband(parts);
    }
}
