using ArcCreate.Schematics.Blueprints;
using ArcCreate.Schematics.Files;
using ArcCreate.Schematics.Templates;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Schematics.Printing;

internal sealed class PrintJob : IPrintRule
{
    private const int CellsPerTick = 32768;
    private const int BlocksPerTick = 1024;

    private readonly Level _level;
    private readonly Blueprint _blueprint;
    private SchematicPrinter _printer;

    internal PrintJob(Level level, Blueprint blueprint)
    {
        _level = level;
        _blueprint = blueprint;
    }

    internal bool Advance()
    {
        if (_printer == null)
        {
            SchematicLoad load = ServerSchematics.Find(_blueprint.Key);
            if (!load.IsDone)
                return false;
            if (load.Template == null)
                return true;
            _printer = new SchematicPrinter(new SchematicLevel(_level, load.Template, _blueprint.Placement));
        }

        int budget = CellsPerTick;
        for (int placed = 0; placed < BlocksPerTick && _printer.Advance(ref budget);)
        {
            if (!_printer.ShouldPlace(_level, this) || _printer.MakePart(_level) is not { } part)
                continue;
            part.Place(_level);
            placed++;
        }

        return _printer.Stage == PrintStage.Done;
    }

    bool IPrintRule.Allows(BlockPos pos, BlockState state, BlockState replaced, BlockState replacedPartner)
    {
        Block block = state.GetBlock();
        return block != Blocks.StructureVoid &&
               (block != Blocks.Air || WorldRules.IsOn(_level, WorldRules.PrintsAir));
    }
}
