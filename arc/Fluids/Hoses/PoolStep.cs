using ConsolesForever.Core;

namespace ArcCreate.Fluids.Hoses;

internal readonly struct PoolStep
{
    internal PoolStep(BlockPos pos, int distance)
    {
        Pos = pos;
        Distance = distance;
    }

    internal BlockPos Pos { get; }
    internal int Distance { get; }
}
