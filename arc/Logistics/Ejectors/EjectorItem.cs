using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Logistics.Ejectors;

internal sealed class EjectorItem : KineticItem
{
    internal EjectorItem(EjectorBlock block) : base(block)
    {
    }

    internal static bool IsHeldBy(Player player) => player.GetMainHandItem().GetItem() is EjectorItem;

    internal static InteractionResult Select(Player player, Level level, InteractionHand hand, HitResult hit)
    {
        if (!player.IsSneaking() || player.IsSpectator() || player.GetItemInHand(hand).GetItem() is not EjectorItem)
            return InteractionResult.Pass;
        if (level.IsClientSide && hand == InteractionHand.MainHand && player is LocalPlayer local)
            EjectorAim.Of(local.UserIndex).Select(local, hit.AsBlockPos);
        return InteractionResult.Success;
    }

    public override bool CanAttackBlock(BlockState state, Level level, BlockPos pos, Player player)
    {
        return !player.IsSneaking();
    }
}
