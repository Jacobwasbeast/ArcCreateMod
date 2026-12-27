using System;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Kinetics;

public sealed class PoleItem : BlockItem
{
    private readonly Block _block;
    private readonly Func<BlockState, DirectionAxis> _findAxis;

    public PoleItem(Block block, Func<BlockState, DirectionAxis> findAxis) : base(block)
    {
        _block = block;
        _findAxis = findAxis;
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        return AlignedPlacement.IsWanted(player, level, pos, _block)
            ? AlignedPlacement.Extend(player, level, pos, hand, _findAxis, (hitX, hitY, hitZ), simulate)
            : base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, simulate);
    }
}
