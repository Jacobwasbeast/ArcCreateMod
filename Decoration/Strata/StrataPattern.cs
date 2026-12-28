using ConsolesForever.Util.Math;

namespace ArcCreate.Decoration.Strata;

internal sealed class StrataPattern
{
    private readonly StrataLayer[] _layers;

    internal StrataPattern(params StrataLayer[] layers)
    {
        _layers = layers;
    }

    internal StrataLayer RollNext(StrataLayer previous, Random random)
    {
        int total = 0;
        foreach (StrataLayer layer in _layers)
        {
            if (layer != previous)
                total += layer.Weight;
        }

        int rolled = random.NextInt(total);
        foreach (StrataLayer layer in _layers)
        {
            if (layer == previous)
                continue;
            rolled -= layer.Weight;
            if (rolled < 0)
                return layer;
        }

        return previous;
    }
}
