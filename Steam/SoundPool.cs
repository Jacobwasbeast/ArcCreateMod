using System;
using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Steam;

internal sealed class SoundPool
{
    private const int MostAtOnce = 4;
    private const int MergeTicks = 2;

    private readonly Action<Level, BlockPos> _play;
    private readonly List<BlockPos> _queued = new();
    private int _ticks;

    internal SoundPool(Action<Level, BlockPos> play)
    {
        _play = play;
    }

    internal void Add(BlockPos pos) => _queued.Add(pos);

    internal void Tick(Level level)
    {
        if (_queued.Count == 0 || ++_ticks < MergeTicks)
            return;
        _ticks = 0;
        for (int played = 0; played < MostAtOnce && _queued.Count > 0; played++)
        {
            int index = level.Random.NextInt(_queued.Count);
            _play(level, _queued[index]);
            _queued.RemoveAt(index);
        }

        _queued.Clear();
    }
}
