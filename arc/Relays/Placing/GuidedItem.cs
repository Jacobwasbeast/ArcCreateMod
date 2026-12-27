using System;
using ArcCreate.Kinetics;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Relays.Placing;

public sealed class GuidedItem : KineticItem
{
    private readonly Func<Level, BlockPos, HitPoint, PlacementSpot?> _find;

    internal GuidedItem(ShaftBlock block, Func<Level, BlockPos, HitPoint, PlacementSpot?> find) : base(block)
    {
        _find = find;
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        if (player.IsSneaking() || _find(level, pos, new HitPoint(hitX, hitY, hitZ)) is not { } spot ||
            !PlacementAid.MayPlace(player, level, spot.Pos, spot.State))
            return base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, simulate);
        if (!simulate)
            PlacementAid.Place(player, level, hand, spot.Pos, spot.State);
        return InteractionResult.Success;
    }
}
