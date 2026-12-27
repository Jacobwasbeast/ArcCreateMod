using System;
using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels;

namespace ArcCreate.Decoration.Bells;

internal sealed class SoulPulse
{
    private const int TicksPerLayer = 6;
    private const int LingerTicks = 100;

    private readonly BlockPos _pos;
    private readonly int _distance;
    private int _ticks;

    internal SoulPulse(Level level, BlockPos pos, int distance)
    {
        Level = level;
        _pos = pos;
        _distance = distance;
        _ticks = distance * TicksPerLayer;
    }

    internal Level Level { get; }
    internal List<BlockPos> Shown { get; } = new();
    internal bool IsFinished => _ticks <= -LingerTicks;

    internal void Tick(HashSet<BlockPos> occupied)
    {
        _ticks--;
        if (_ticks < 0 || _ticks % TicksPerLayer != 0)
            return;
        while (!ShowLayer(_distance - _ticks / TicksPerLayer, occupied) && _ticks > 0)
            _ticks -= TicksPerLayer;
    }

    private bool ShowLayer(int layer, HashSet<BlockPos> occupied)
    {
        bool isAnyFree = false;
        for (int x = -layer; x <= layer; x++)
        for (int y = -layer; y <= layer; y++)
        for (int z = -layer; z <= layer; z++)
        {
            if (Math.Max((int)Math.Round(Math.Sqrt(x * x + y * y + z * z)), 1) != layer)
                continue;
            BlockPos pos = _pos.Offset(x, y, z);
            if (!NaturalMobSpawner.IsSpawnPositionOk(SpawnPlacementType.OnGround, Level, pos, 1, 1))
                continue;
            isAnyFree = true;
            if (!occupied.Add(pos))
                continue;
            Shown.Add(pos);
            Show(pos);
        }

        return isAnyFree;
    }

    private void Show(BlockPos pos)
    {
        if (!SoulPulses.IsDark(Level, pos))
            return;
        Level.AddParticle(CreateBells.Soul, pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, 0.0, 0.0, 0.0, Array.Empty<int>());
        Level.AddParticle(CreateBells.SoulBase, pos.X + 0.5, pos.Y, pos.Z + 0.5, 0.0, 0.0, 0.0, Array.Empty<int>());
    }
}
