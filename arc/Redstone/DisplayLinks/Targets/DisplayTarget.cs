using System.Collections.Generic;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Redstone.DisplayLinks.Targets;

internal abstract class DisplayTarget
{
    internal virtual string LineKey => "create.display_target.line";

    internal abstract DisplaySpace Measure(Level level, BlockPos pos);

    internal abstract void Write(DisplayContext context, int line, IReadOnlyList<DisplayRow> rows);

    internal virtual AABB GetBounds(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        return state.GetBlock().GetShape(state, level, pos).Move(pos);
    }
}
