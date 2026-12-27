using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Textures;

namespace ArcCreate.Rendering;

internal sealed class JoinedSprite
{
    internal const int Tiles = Grid * Grid;
    private const int Grid = 4;
    private const float TileSize = 16.0f / Grid;

    private readonly TextureAtlasSprite _single;
    private readonly TextureAtlasSprite _joined;

    internal JoinedSprite(IIconRegister atlas, string name)
    {
        _single = atlas.RegisterIcon(CreateMod.Id + ":block/" + name);
        _joined = atlas.RegisterIcon(CreateMod.Id + ":block/" + name + "_connected");
    }

    internal static int GetTile(bool up, bool down, bool left, bool right)
    {
        int column = left ? right ? 2 : 3 : right ? 1 : 0;
        int row = up ? down ? 1 : 2 : down ? 0 : 3;
        return row * Grid + column;
    }

    internal bool Covers(JavaModelQuad quad) => quad.Sprite == _single;

    internal JavaModelQuad Apply(JavaModelQuad quad, int tile)
    {
        var moved = new JavaModelQuad
        {
            Position = quad.Position,
            Sprite = _joined,
            CullFace = quad.CullFace,
            Face = quad.Face,
            TintIndex = quad.TintIndex,
            Shade = quad.Shade,
            AmbientOcclusion = quad.AmbientOcclusion,
            Emission = quad.Emission,
            AxisAligned = quad.AxisAligned
        };
        for (int i = 0; i < quad.Uv.Length; i++)
            Move(quad.Uv[i], tile, moved.Uv[i]);
        Move(quad.UvCentre, tile, moved.UvCentre);
        return moved;
    }

    private static void Move(float[] from, int tile, float[] to)
    {
        to[0] = from[0] / Grid + tile % Grid * TileSize;
        to[1] = from[1] / Grid + tile / Grid * TileSize;
    }
}
