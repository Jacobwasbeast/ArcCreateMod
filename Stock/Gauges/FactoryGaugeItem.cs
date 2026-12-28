using ArcCreate.Notices;
using ArcCreate.Stock.Links;
using ArcCreate.Stock.Networks;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Stock.Gauges;

public sealed class FactoryGaugeItem : LinkedItem
{
    private const string UntunedKey = GaugeRules.KeyPrefix + "tune_before_placing";

    public FactoryGaugeItem(Block block) : base(block)
    {
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        if (!player.IsSneaking() && FindNetwork(level, pos, direction, hitX, hitY, hitZ) != null)
            return base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, simulate);
        ItemInstance held = player.GetItemInHand(hand);
        if (!IsTuned(held))
        {
            if (simulate || level.IsClientSide)
                return InteractionResult.Fail;
            StockSounds.Deny(level, pos);
            PlayerNotice.Tell(player, UntunedKey);
            return InteractionResult.Fail;
        }

        BlockPos cell = level.GetBlockState(pos).GetBlock() is FactoryGaugeBlock ? pos : pos.Relative(direction);
        BlockPos offset = pos - cell;
        long network = NetworkTag.Read(held);
        if (level.GetBlockEntity(cell) is FactoryGaugeBlockEntity gauge)
            return AddTo(gauge, network, offset.X + hitX, offset.Y + hitY, offset.Z + hitZ, player, held, direction,
                simulate);
        InteractionResult result = base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, simulate);
        if (result == InteractionResult.Success && !simulate &&
            level.GetBlockEntity(cell) is FactoryGaugeBlockEntity placed)
            placed.Add(placed.FindSlot(offset.X + hitX, offset.Y + hitY, offset.Z + hitZ), network);
        return result;
    }

    private static InteractionResult AddTo(FactoryGaugeBlockEntity gauge, long network, float hitX, float hitY,
        float hitZ, Player player, ItemInstance held, Direction direction, bool simulate)
    {
        int slot = gauge.FindSlot(hitX, hitY, hitZ);
        if (gauge.GetPanel(slot) != null || !player.MayUseItemAt(gauge.Pos, direction, held))
            return InteractionResult.Fail;
        if (simulate)
            return InteractionResult.Success;
        gauge.Add(slot, network);
        PlayerNotice.Tell(player, ConnectedKey);
        if (!player.Abilities.Instabuild)
            held.Shrink(1);
        return InteractionResult.Success;
    }
}
