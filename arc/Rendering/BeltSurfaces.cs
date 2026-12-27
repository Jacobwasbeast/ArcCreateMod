using Arc.Api.Client.Models;

namespace ArcCreate.Rendering;

internal static class BeltSurfaces
{
    private static readonly BeltSurface[] s_top = Load("start", "middle", "end");
    private static readonly BeltSurface[] s_bottom = Load("start_bottom", "middle_bottom", "end_bottom");
    private static readonly BeltSurface[] s_diagonal = Load("diagonal_start", "diagonal_middle", "diagonal_end");

    internal static BeltSurface Top(int part) => s_top[part];

    internal static BeltSurface Bottom(int part) => s_bottom[part];

    internal static BeltSurface Diagonal(int part) => s_diagonal[part];

    internal static void Request(ModelLoadingContext context)
    {
        foreach (BeltSurface[] surfaces in new[] { s_top, s_bottom, s_diagonal })
            foreach (BeltSurface surface in surfaces)
                surface.Request(context);
    }

    private static BeltSurface[] Load(string start, string middle, string end)
    {
        return new[] { new BeltSurface(start), new BeltSurface(middle), new BeltSurface(end) };
    }
}
