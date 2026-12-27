namespace ArcCreate.Machines;

internal sealed class PressMode
{
    private static readonly PressMode[] s_all =
    {
        new(0, 1.0f, 1.0), new(1, 19.0f / 16.0f, 1.25), new(2, 22.0f / 16.0f, 1.5)
    };

    private PressMode(int id, float reach, double crumbDepth)
    {
        Id = id;
        Reach = reach;
        CrumbDepth = crumbDepth;
    }

    internal static PressMode Ground => s_all[0];
    internal static PressMode Belt => s_all[1];
    internal static PressMode Basin => s_all[2];

    internal int Id { get; }
    internal float Reach { get; }
    internal double CrumbDepth { get; }

    internal static PressMode ById(int id) => id >= 0 && id < s_all.Length ? s_all[id] : Ground;
}
