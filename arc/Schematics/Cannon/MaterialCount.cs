using ArcCreate.Schematics.Printing;
using ArcCreate.Schematics.Requirements;
using ConsolesForever.Levels;

namespace ArcCreate.Schematics.Cannon;

internal sealed class MaterialCount
{
    private const int CellsPerTick = 16384;
    private const int PartsPerTick = 512;

    private readonly Level _level;
    private readonly SchematicPrinter _printer;
    private readonly IPrintRule _rule;

    internal MaterialCount(Level level, SchematicPrinter printer, IPrintRule rule)
    {
        _level = level;
        _printer = printer;
        _rule = rule;
    }

    internal MaterialList List { get; } = new();
    internal int Parts { get; private set; }

    internal bool Advance()
    {
        int cells = CellsPerTick;
        int parts = PartsPerTick;
        while (parts > 0 && _printer.Advance(ref cells))
        {
            if (!_level.HasChunkAt(_printer.Target))
            {
                List.IsPartial = true;
                continue;
            }

            if (!_printer.ShouldPlace(_level, _rule))
                continue;
            parts--;
            ItemRequirement cost = _printer.GetCost(_level);
            if (cost.IsInvalid || cost.IsEmpty)
                continue;
            List.Add(cost);
            Parts++;
        }

        return _printer.Stage == PrintStage.Done;
    }
}
