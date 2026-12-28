using System;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;

namespace ArcCreate.Breaking;

internal sealed class BlockBreaker
{
    private const string ProgressTag = "Progress";
    private const string WaitTag = "NextTick";
    private const string TargetTag = "Breaking";
    private const int Finished = 10;
    private const int NotShown = -1;
    private const int RetryInterval = 10;
    private const float FullSpeed = 100.0f;
    private const float HitVolume = 0.25f;
    private const float HitRange = 16.0f;
    private static int s_breakers;

    private readonly int _id = NextId();
    private readonly Func<BlockPos, BlockState, float, bool> _canBreak;
    private BlockPos _target;
    private int _progress;
    private int _wait;
    private int _untilRetry;

    internal BlockBreaker(Func<BlockPos, BlockState, float, bool> canBreak)
    {
        _canBreak = canBreak;
    }

    internal static int NextId() => -++s_breakers;

    internal void RetryNextTick() => _wait = 1;

    internal void Restart() => _wait = 0;

    internal bool Advance(Level level, BlockPos machine, BlockPos target, float speed)
    {
        if (!target.Equals(_target))
            Cancel(level);
        _target = target;
        if (_wait < 0)
        {
            if (--_untilRetry <= 0)
                RetryNextTick();
            return false;
        }

        if (_wait-- > 0)
            return false;
        _untilRetry = RetryInterval;
        BlockState state = level.GetBlockState(target);
        float hardness = state.GetDestroySpeed(level, target);
        if (!_canBreak(target, state, hardness))
        {
            Cancel(level);
            return false;
        }

        float strength = Math.Abs(speed) / FullSpeed;
        int most = Finished - _progress;
        float gain = strength / hardness;
        _progress += gain >= most ? most : Math.Max((int)gain, 1);
        level.PlaySound(null, machine, state.GetBlock().GetSoundType().HitSound, SoundSource.Blocks, HitVolume, 1.0f,
            HitRange);
        if (_progress >= Finished)
        {
            Cancel(level);
            return true;
        }

        _wait = (int)(hardness / strength);
        level.DestroyBlockProgress(_id, target, _progress);
        return false;
    }

    internal void Cancel(Level level)
    {
        if (_progress == 0)
            return;
        _progress = 0;
        level.DestroyBlockProgress(_id, _target, NotShown);
    }

    internal void Load(CompoundTag tag)
    {
        _progress = tag.GetInt(ProgressTag);
        _wait = tag.GetInt(WaitTag);
        if (tag.Contains(TargetTag))
            _target = BlockPos.DecompressBlockPos(tag.GetLong(TargetTag));
    }

    internal void Save(CompoundTag tag)
    {
        tag.PutInt(ProgressTag, _progress);
        tag.PutInt(WaitTag, _wait);
        if (_progress != 0)
            tag.PutLong(TargetTag, _target.CompressBlockPos());
    }
}
