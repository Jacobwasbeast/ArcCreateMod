using System.Collections.Generic;
using ArcCreate.Breaking;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Deployers;

internal sealed class DeployerHand
{
    private const float Stages = 10.0f;
    private const int NotShown = -1;
    private readonly int _breakId = BlockBreaker.NextId();
    private BlockPos? _target;
    private float _progress;

    internal BlockPos? Target => _target;
    internal ItemInstance Held { get; set; } = ItemInstance.Empty;
    internal List<ItemInstance> Extra { get; } = new();
    internal ItemInstance Used { get; set; } = ItemInstance.Empty;
    internal string Owner { get; set; } = "";

    internal bool Punch(Level level, BlockPos target, float strength)
    {
        if (_target is { } last && !last.Equals(target))
            StopPunching(level);
        float before = _progress;
        _progress += strength;
        if (_progress is <= 0.0f or >= 1.0f)
        {
            bool isBroken = _progress >= 1.0f;
            _target = target;
            StopPunching(level);
            return isBroken;
        }

        _target = target;
        if ((int)(before * Stages) != (int)(_progress * Stages))
            level.DestroyBlockProgress(_breakId, target, (int)(_progress * Stages));
        return false;
    }

    internal void StopPunching(Level level)
    {
        _progress = 0.0f;
        if (_target is not { } target)
            return;
        _target = null;
        level.DestroyBlockProgress(_breakId, target, NotShown);
    }

    internal void CheckTarget(Level level)
    {
        if (_target is { } target && level.GetBlockState(target).GetBlock() == Blocks.Air)
            StopPunching(level);
    }
}
