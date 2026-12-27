using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Textures;

namespace ArcCreate.Rendering.Connected;

internal sealed class JoinedQuad
{
    private const float SpriteSize = 16.0f;

    private readonly JavaModelQuad _plain;
    private readonly TextureAtlasSprite _joined;
    private readonly JavaModelQuad[] _tiles;

    internal JoinedQuad(JavaModelQuad plain, JoinedSheet sheet, TextureAtlasSprite joined)
    {
        _plain = plain;
        _joined = joined;
        Sheet = sheet;
        _tiles = new JavaModelQuad[sheet.Layout.Count];
    }

    internal JoinedSheet Sheet { get; }

    internal JavaModelQuad Get(TileJoins joins)
    {
        int index = Sheet.Layout.IndexOf(joins);
        return _tiles[index] ??= Cut(Sheet.Layout.GetTile(index), Sheet.Layout.Grid);
    }

    private JavaModelQuad Cut(int tile, int grid)
    {
        JavaModelQuad moved = QuadCopy.Make(_plain, _joined);
        for (int i = 0; i < _plain.Uv.Length; i++)
            Move(_plain.Uv[i], tile, grid, moved.Uv[i]);
        Move(_plain.UvCentre, tile, grid, moved.UvCentre);
        return moved;
    }

    private static void Move(float[] from, int tile, int grid, float[] to)
    {
        to[0] = (from[0] + tile % grid * SpriteSize) / grid;
        to[1] = (from[1] + tile / grid * SpriteSize) / grid;
    }
}
