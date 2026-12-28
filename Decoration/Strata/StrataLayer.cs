using ConsolesForever.Blocks;
using ConsolesForever.Util.Math;

namespace ArcCreate.Decoration.Strata;

internal sealed class StrataLayer
{
    private readonly Block[] _blocks;

    internal StrataLayer(int weight, int thinnest, int thickest, params Block[] blocks)
    {
        Weight = weight;
        Thinnest = thinnest;
        Thickest = thickest;
        _blocks = blocks;
    }

    internal int Weight { get; }
    internal int Thinnest { get; }
    internal int Thickest { get; }

    internal Block Roll(Random random)
    {
        return _blocks.Length switch
        {
            0 => null,
            1 => _blocks[0],
            _ => _blocks[random.NextInt(_blocks.Length)]
        };
    }
}
