using System.Collections.Generic;
using ArcCreate.Arms.Points;
using ArcCreate.Settings.Server;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Arms;

internal sealed class ArmPoints
{
    internal const int MostPoints = 512;

    private ListTag _unresolved;

    internal List<ArmPoint> Inputs { get; } = new();
    internal List<ArmPoint> Outputs { get; } = new();
    internal bool IsAssigned { get; private set; }
    internal int Count => _unresolved?.Size() ?? Inputs.Count + Outputs.Count;
    internal bool HasBurner => HasBurnerAmong(Inputs) || HasBurnerAmong(Outputs);
    internal bool HasMusic => HasMusicAmong(Inputs) || HasMusicAmong(Outputs);

    internal static bool IsInRange(BlockPos arm, BlockPos pos)
    {
        BlockPos offset = pos - arm;
        int range = LogisticsSettings.ArmRange.Value;
        return offset.X * offset.X + offset.Y * offset.Y + offset.Z * offset.Z < range * range;
    }

    internal static ListTag Save(List<ArmPoint> points, BlockPos arm)
    {
        var list = new ListTag();
        AddTo(list, points, arm);
        return list;
    }

    internal ListTag Save(BlockPos arm)
    {
        if (_unresolved != null)
            return _unresolved;
        ListTag list = Save(Inputs, arm);
        AddTo(list, Outputs, arm);
        return list;
    }

    internal void Assign(ListTag points)
    {
        _unresolved = points;
        IsAssigned = true;
    }

    internal bool Resolve(Level level, BlockPos arm)
    {
        if (_unresolved == null || !IsLoaded(level, arm))
            return false;
        Inputs.Clear();
        Outputs.Clear();
        for (int i = 0; i < _unresolved.Size(); i++)
            if (ArmPoint.Load(_unresolved.GetCompound(i), level, arm) is { } point)
                (point.IsInput ? Inputs : Outputs).Add(point);
        _unresolved = null;
        return true;
    }

    private static void AddTo(ListTag list, List<ArmPoint> points, BlockPos arm)
    {
        foreach (ArmPoint point in points)
            list.Add(point.Save(arm));
    }

    private static bool IsLoaded(Level level, BlockPos arm)
    {
        int reach = LogisticsSettings.ArmRange.Value + 1;
        return level.HasChunkAt(arm + new BlockPos(-reach, 0, -reach)) &&
               level.HasChunkAt(arm + new BlockPos(-reach, 0, reach)) &&
               level.HasChunkAt(arm + new BlockPos(reach, 0, -reach)) &&
               level.HasChunkAt(arm + new BlockPos(reach, 0, reach));
    }

    private static bool HasBurnerAmong(List<ArmPoint> points)
    {
        foreach (ArmPoint point in points)
            if (point is BurnerPoint)
                return true;
        return false;
    }

    private static bool HasMusicAmong(List<ArmPoint> points)
    {
        foreach (ArmPoint point in points)
            if (point.HasMusic)
                return true;
        return false;
    }
}
