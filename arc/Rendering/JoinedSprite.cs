using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class JoinedSprite
{
    internal const int Tiles = Grid * Grid;
    private const int Grid = 4;
    private const float SpriteSize = 16.0f;

    private readonly TextureAtlasSprite _single;
    private readonly TextureAtlasSprite _joined;
    private readonly int _grid;

    internal JoinedSprite(IIconRegister atlas, string name, int grid = Grid)
        : this(atlas, name, name + "_connected", grid)
    {
    }

    internal JoinedSprite(IIconRegister atlas, string single, string joined, int grid = Grid)
    {
        _grid = grid;
        _single = atlas.RegisterIcon(CreateMod.Id + ":block/" + single);
        _joined = atlas.RegisterIcon(CreateMod.Id + ":block/" + joined);
    }

    internal static int GetTile(bool[] isJoined, Direction up, Direction right)
    {
        return GetTile(isJoined[up.Data3D], isJoined[up.GetOpposite().Data3D],
            isJoined[right.GetOpposite().Data3D], isJoined[right.Data3D]);
    }

    private static int GetTile(bool up, bool down, bool left, bool right)
    {
        int column = left ? right ? 2 : 3 : right ? 1 : 0;
        int row = up ? down ? 1 : 2 : down ? 0 : 3;
        return row * Grid + column;
    }

    internal bool Covers(JavaModelQuad quad) => quad.Sprite == _single;

    internal JavaModelQuad Apply(JavaModelQuad quad, int tile)
    {
        JavaModelQuad moved = QuadCopy.Make(quad, _joined);
        for (int i = 0; i < quad.Uv.Length; i++)
            Move(quad.Uv[i], tile, moved.Uv[i]);
        Move(quad.UvCentre, tile, moved.UvCentre);
        return moved;
    }

    private void Move(float[] from, int tile, float[] to)
    {
        to[0] = (from[0] + tile % _grid * SpriteSize) / _grid;
        to[1] = (from[1] + tile / _grid * SpriteSize) / _grid;
    }
}
