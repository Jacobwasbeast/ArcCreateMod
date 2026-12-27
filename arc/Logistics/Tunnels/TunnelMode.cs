namespace ArcCreate.Logistics.Tunnels;

internal sealed class TunnelMode
{
    private const string KeyPrefix = "create.tunnel.selection_mode.";
    private static readonly TunnelMode[] s_all =
    {
        new("split", splits: true, takesTurns: true),
        new("forced_split", splits: true, takesTurns: true, isForced: true),
        new("round_robin", takesTurns: true),
        new("forced_round_robin", takesTurns: true, isForced: true),
        new("prefer_nearest"),
        new("randomize", isRandom: true),
        new("synchronize", isSynchronized: true)
    };

    private TunnelMode(string name, bool splits = false, bool takesTurns = false, bool isForced = false,
        bool isRandom = false, bool isSynchronized = false)
    {
        Key = KeyPrefix + name;
        Splits = splits;
        TakesTurns = takesTurns;
        IsForced = isForced;
        IsRandom = isRandom;
        IsSynchronized = isSynchronized;
    }

    internal static TunnelMode First => s_all[0];

    internal string Key { get; }
    internal bool Splits { get; }
    internal bool TakesTurns { get; }
    internal bool IsForced { get; }
    internal bool IsRandom { get; }
    internal bool IsSynchronized { get; }
    internal int Id => System.Array.IndexOf(s_all, this);

    internal static TunnelMode Find(string name) => System.Array.Find(s_all, mode => mode.Key == KeyPrefix + name);

    internal static TunnelMode Get(int id) => s_all[(id % s_all.Length + s_all.Length) % s_all.Length];
}
