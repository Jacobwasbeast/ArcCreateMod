using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Belts;

internal readonly struct BeltEnd
{
    private const float TargetMargin = 0.25f;
    private const float WallMargin = 0.45f;

    private BeltEnd(IBeltTarget target, bool isBlocked)
    {
        Target = target;
        IsBlocked = isBlocked;
    }

    internal IBeltTarget Target { get; }
    internal bool IsBlocked { get; }
    internal float Margin => Target != null ? TargetMargin : IsBlocked ? WallMargin : 0.0f;

    internal static BeltEnd Find(Level level, BlockPos next, Direction movement)
    {
        if (level.GetBlockEntity(next) is IBeltTarget target)
            return new BeltEnd(target, false);
        BlockState state = level.GetBlockState(next);
        return new BeltEnd(null, state.GetBlock().GetBlockFaceShape(level, state, next, movement.GetOpposite()) ==
                                 BlockFaceShape.Solid);
    }
}
