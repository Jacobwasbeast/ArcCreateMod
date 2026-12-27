using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Logistics.Funnels;

public sealed class FunnelItem : BlockItem
{
    public FunnelItem(FunnelBlock block) : base(block)
    {
    }

    internal static InteractionResult Use(Player player, Level level, InteractionHand hand, HitResult hit)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (held.GetItem() is not FunnelItem funnel || player.IsSneaking() || !player.Abilities.MayBuild)
            return InteractionResult.Pass;
        BlockPos pos = hit.AsBlockPos;
        int count = held.GetCount();
        InteractionResult result = funnel.UseOn(player, level, pos, hand, hit.Direction,
            (float)(hit.Location.X - pos.X), (float)(hit.Location.Y - pos.Y), (float)(hit.Location.Z - pos.Z), false);
        if (player.Abilities.Instabuild)
            held.SetCount(count);
        return result;
    }
}
