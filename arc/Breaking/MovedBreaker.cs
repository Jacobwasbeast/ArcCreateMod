using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Breaking;

internal sealed class MovedBreaker
{
    private const string TargetTag = "BreakingPos";
    private const string WaitTag = "WaitingTicks";
    private const string RetryTag = "LastPos";

    private readonly BlockBreaker _breaker = new((_, _, _) => true);
    private BlockPos? _retry;
    private int _wait;

    internal MovedBreaker(CompoundTag data)
    {
        _breaker.Load(data);
        Target = Load(data, TargetTag);
        _retry = Load(data, RetryTag);
        _wait = data.GetInt(WaitTag);
    }

    internal BlockPos? Target { get; private set; }

    internal void Begin(BlockPos target)
    {
        Target = target;
        _breaker.Restart();
    }

    internal bool Advance(Level level, BlockPos target, float speed) => _breaker.Advance(level, target, target, speed);

    internal void Cancel(Level level)
    {
        _breaker.Cancel(level);
        Target = null;
    }

    internal void RetryAfter(BlockPos pos, int ticks)
    {
        _retry = pos;
        _wait = ticks;
    }

    internal bool Wait(out BlockPos? ready)
    {
        ready = null;
        if (_retry == null)
            return false;
        if (_wait-- > 0)
            return true;
        ready = _retry;
        _retry = null;
        return false;
    }

    internal void Save(CompoundTag data)
    {
        _breaker.Save(data);
        Save(data, TargetTag, Target);
        Save(data, RetryTag, _retry);
        data.PutInt(WaitTag, _wait);
    }

    private static BlockPos? Load(CompoundTag data, string name)
    {
        return data.Contains(name) ? BlockPos.DecompressBlockPos(data.GetLong(name)) : null;
    }

    private static void Save(CompoundTag data, string name, BlockPos? pos)
    {
        if (pos is BlockPos present)
            data.PutLong(name, present.CompressBlockPos());
        else
            data.Remove(name);
    }
}
