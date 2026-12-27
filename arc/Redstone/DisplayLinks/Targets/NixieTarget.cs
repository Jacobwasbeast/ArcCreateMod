using System.Collections.Generic;
using ArcCreate.Decoration.Displays;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Redstone.DisplayLinks.Targets;

internal sealed class NixieTarget : DisplayTarget
{
    private const int LettersPerTube = 2;

    internal override string LineKey => "create.display_target.single_line";

    internal override DisplaySpace Measure(Level level, BlockPos pos)
    {
        return new DisplaySpace(1, NixieRow.CountTubes(level, pos) * LettersPerTube);
    }

    internal override void Write(DisplayContext context, int line, IReadOnlyList<DisplayRow> rows)
    {
        NixieRow.ShowText(context.Level, context.TargetPos, rows.Count == 0 ? "" : rows[0].Text);
    }

    internal override AABB GetBounds(Level level, BlockPos pos) => NixieRow.GetBounds(level, pos);
}
