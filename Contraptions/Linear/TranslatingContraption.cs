using System.Collections.Generic;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Linear;

internal abstract class TranslatingContraption : Contraption
{
    private readonly List<BlockPos>[] _leading = new List<BlockPos>[Direction.Values.Count];

    internal List<BlockPos> GetLeading(Level level, Direction towards)
    {
        return _leading[towards.Data3D] ??= FindLeading(level, towards);
    }

    internal virtual bool PassesInto(BlockPos local, BlockState state, Direction towards) => false;

    internal override void RebuildColliders()
    {
        System.Array.Clear(_leading);
        base.RebuildColliders();
    }

    private List<BlockPos> FindLeading(Level level, Direction towards)
    {
        ContraptionLevel shown = ContraptionLevel.Of(level);
        shown.Show(this);
        var solid = new HashSet<BlockPos>();
        var boxes = new List<AABB>();
        foreach (MovedBlock block in Blocks.Values)
        {
            boxes.Clear();
            AddCollision(shown, block, boxes);
            if (boxes.Count > 0)
                solid.Add(block.Pos);
        }

        var leading = new List<BlockPos>();
        foreach (BlockPos pos in solid)
            if (!solid.Contains(pos.Relative(towards)))
                leading.Add(pos);
        return leading;
    }
}
