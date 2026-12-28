using ConsolesForever.Core;

namespace ArcCreate.Crushing;

internal sealed class ProcessedAt
{
    internal ProcessedAt(BlockPos pos)
    {
        Pos = pos;
    }

    internal BlockPos Pos { get; }
}
