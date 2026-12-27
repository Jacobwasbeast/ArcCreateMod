using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Arms;

internal sealed class ArmItem : KineticItem
{
    internal ArmItem(ArmBlock block) : base(block)
    {
    }

    internal static bool IsHeldBy(Player player) => player.GetMainHandItem().GetItem() is ArmItem;

    internal static InteractionResult KeepBlock(Player player, Level level, InteractionHand hand, HitResult hit)
    {
        return hand == InteractionHand.MainHand && IsHeldBy(player) && !player.IsSpectator() &&
               ArmPointTypes.FindClicked(level, hit.AsBlockPos, hit.Direction) != null
            ? InteractionResult.Success
            : InteractionResult.Pass;
    }

    public override bool CanAttackBlock(BlockState state, Level level, BlockPos pos, Player player)
    {
        return ArmPointTypes.Find(level, pos) == null;
    }
}
