using System;

namespace ArcCreate.Arms;

internal sealed class ArmOrder
{
    private const string KeyPrefix = "create.mechanical_arm.selection_mode.";
    private static readonly ArmOrder[] s_all =
    {
        new("round_robin", startsOver: true),
        new("forced_round_robin", isForced: true),
        new("prefer_first", prefersFirst: true)
    };

    private readonly bool _startsOver;
    private readonly bool _isForced;
    private readonly bool _prefersFirst;

    private ArmOrder(string name, bool startsOver = false, bool isForced = false, bool prefersFirst = false)
    {
        Key = KeyPrefix + name;
        _startsOver = startsOver;
        _isForced = isForced;
        _prefersFirst = prefersFirst;
    }

    internal static ArmOrder First => s_all[0];

    internal string Key { get; }
    internal int Id => Array.IndexOf(s_all, this);
    internal ArmOrder Next => Get(Id + 1);

    internal static ArmOrder Get(int id) => s_all[id % s_all.Length];

    internal int GetStart(int last) => _prefersFirst ? 0 : last + 1;

    internal int GetEnd(int last, int count) => _isForced ? Math.Min(last + 2, count) : count;

    internal int GetNextLast(int last, int found, int count)
    {
        if (found >= 0)
            last = found;
        else if (_startsOver)
            last = -1;
        return last == count - 1 ? -1 : last;
    }
}
