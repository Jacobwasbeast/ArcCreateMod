using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Equipment.Symmetry;

internal sealed class MirrorAlignment
{
    private readonly Flip[][] _images;

    internal MirrorAlignment(string name, float degrees, params Flip[][] images)
    {
        NameKey = "create.orientation." + name;
        Degrees = degrees;
        _images = images;
    }

    internal string NameKey { get; }
    internal float Degrees { get; }
    internal int ImageCount => _images.Length;

    internal BlockPos Reflect(int image, BlockPos centre, BlockPos pos)
    {
        BlockPos offset = pos - centre;
        foreach (Flip flip in _images[image])
            offset = flip.Apply(offset);
        return centre.Offset(offset);
    }

    internal BlockState Reflect(int image, BlockState state)
    {
        foreach (Flip flip in _images[image])
            state = flip.Apply(state);
        return state;
    }
}
