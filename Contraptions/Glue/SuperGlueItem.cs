using System;
using ArcCreate.Contraptions.Chassis;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Glue;

public sealed class SuperGlueItem : Item
{
    private const int Uses = 99;

    public SuperGlueItem()
    {
        SetMaxStackSize(1);
        SetMaxDamage(Uses);
    }

    internal static bool IsHeldBy(Player player) => player.GetMainHandItem().GetItem() is SuperGlueItem;

    internal static bool HasEnough(Player player, int amount)
    {
        return player.Abilities.Instabuild || Use(player, amount, true);
    }

    internal static void Spend(Player player, int amount)
    {
        if (!player.Abilities.Instabuild)
            Use(player, amount, false);
    }

    internal static InteractionResult KeepBlock(Player player, Level level, InteractionHand hand, HitResult hit)
    {
        return hand == InteractionHand.MainHand && IsHeldBy(player) && !player.IsSneaking() &&
               !ChassisBlock.CanBeSticky(level.GetBlockState(hit.AsBlockPos), hit.Direction)
            ? InteractionResult.Success
            : InteractionResult.Pass;
    }

    public override bool CanAttackBlock(BlockState state, Level level, BlockPos pos, Player player) => false;

    private static bool Use(Player player, int amount, bool simulate)
    {
        amount -= Use(player.GetMainHandItem(), player, amount, simulate);
        for (uint i = 0; i < player.Inventory.GetContainerSize() && amount > 0; i++)
            if (player.Inventory.GetItem(i) != player.GetMainHandItem())
                amount -= Use(player.Inventory.GetItem(i), player, amount, simulate);
        return amount <= 0;
    }

    private static int Use(ItemInstance stack, Player player, int amount, bool simulate)
    {
        if (stack.IsEmpty() || stack.GetItem() is not SuperGlueItem)
            return 0;
        int used = Math.Min(amount, stack.GetMaxDamage() + 1 - stack.AuxValue);
        if (!simulate && used > 0)
            stack.HurtAndBreak(used, player);
        return used;
    }
}
