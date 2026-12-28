using Arc.Api.Client.Models;

namespace ArcCreate.Rendering;

internal static class BeltSurfaces
{
    private const float TextureWidth = 16.0f;
    private const float TextureHeight = 32.0f;

    private static readonly ScrollingSurface[] s_top = Load("start", "middle", "end");
    private static readonly ScrollingSurface[] s_bottom = Load("start_bottom", "middle_bottom", "end_bottom");
    private static readonly ScrollingSurface[] s_diagonal = Load("diagonal_start", "diagonal_middle", "diagonal_end");

    internal static ScrollingSurface Top(int part) => s_top[part];

    internal static ScrollingSurface Bottom(int part) => s_bottom[part];

    internal static ScrollingSurface Diagonal(int part) => s_diagonal[part];

    internal static void Request(ModelLoadingContext context)
    {
        foreach (ScrollingSurface[] surfaces in new[] { s_top, s_bottom, s_diagonal })
            foreach (ScrollingSurface surface in surfaces)
                surface.Request(context);
    }

    private static ScrollingSurface[] Load(string start, string middle, string end)
    {
        return new[] { Load(start), Load(middle), Load(end) };
    }

    private static ScrollingSurface Load(string name) => new("block/belt/" + name, TextureWidth, TextureHeight);
}
