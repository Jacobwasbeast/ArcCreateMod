using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Settings.Server;
using ArcCreate.Trains.Bogeys;
using ArcCreate.Trains.Targets;
using ArcCreate.Trains.Tracks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Trains.Stations;

internal sealed class AssemblyArea
{
    private const int LeastGap = 3;

    private readonly List<int> _bogeys = new();

    private AssemblyArea(BlockPos track, Direction rear)
    {
        Track = track;
        Rear = rear;
    }

    internal BlockPos Track { get; }
    internal Direction Rear { get; }
    internal int Length { get; private set; }
    internal IReadOnlyList<int> Bogeys => _bogeys;

    internal static AssemblyArea Find(TrackTarget target, Level level)
    {
        BlockPos track = target.Pick.Pos;
        BlockState state = level.GetBlockState(track);
        if (!TrackBlock.Is(state) || FindRear(state, target.IsForward) is not { } rear)
            return null;
        var area = new AssemblyArea(track, rear);
        area.Measure(level, state);
        return area;
    }

    internal BlockPos GetTrack(int offset) => Track.Relative(Rear, offset + 1);

    internal BlockPos GetBogey(int offset) => GetTrack(offset).Above();

    internal int? FindOffset(BlockPos pos)
    {
        BlockPos from = pos - Track;
        int offset = from.X * Rear.StepX + from.Z * Rear.StepZ - 1;
        return offset >= 0 && offset < Length && GetTrack(offset) == pos ? offset : null;
    }

    internal bool Accepts(int offset)
    {
        if (offset != 0 && (offset < LeastGap || _bogeys.Count == 0))
            return false;
        foreach (int bogey in _bogeys)
            if (offset > bogey - LeastGap && offset < bogey + LeastGap)
                return false;
        return true;
    }

    private static Direction FindRear(BlockState state, bool isForward)
    {
        Vector3d axis = TrackBlock.ShapeOf(state).Axes[0] * (isForward ? 1.0 : -1.0);
        int parts = (axis.X != 0.0 ? 1 : 0) + (axis.Y != 0.0 ? 1 : 0) + (axis.Z != 0.0 ? 1 : 0);
        return parts == 1 ? axis.GetNearest() : null;
    }

    private void Measure(Level level, BlockState state)
    {
        while (Length < TrainSettings.LongestTrain.Value && level.GetBlockState(GetTrack(Length)) == state)
        {
            if (_bogeys.Count < TrainSettings.MostBogeys.Value &&
                level.GetBlockState(GetBogey(Length)).GetBlock() is BogeyBlock)
                _bogeys.Add(Length);
            Length++;
        }
    }
}
