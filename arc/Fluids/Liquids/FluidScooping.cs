using Arc.Api.Transfer;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Fluids.Liquids;

internal static class FluidScooping
{
    internal static InteractionResultHolder Use(Player player, Level level, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (held.GetItem() != Items.Bucket || held.GetItem().GetPlayerPOVHitResult(level, player, true) is not
                { Type: HitResultType.Block } hit)
            return new InteractionResultHolder(InteractionResult.Pass, held);
        BlockPos pos = hit.AsBlockPos;
        BlockState state = level.GetBlockState(pos);
        if (!ThickFluidBlock.IsSource(state) || !level.MayInteract(player, pos, state.GetBlock()) ||
            !player.MayUseItemAt(pos, hit.Direction, held))
            return new InteractionResultHolder(InteractionResult.Pass, held);
        if (!level.IsClientSide)
        {
            level.RemoveBlock(pos);
            HeldFluid.Fill(player, hand, FluidVariant.Of((LiquidBlock)state.GetBlock()), player.IsCreative());
        }

        return new InteractionResultHolder(InteractionResult.Success, player.GetItemInHand(hand));
    }
}
