using System.Collections.Generic;
using ArcCreate.Advancements;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Multiblocks;

public sealed class MultiblockItem : BlockItem
{
    public MultiblockItem(Block block) : base(block)
    {
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        List<BlockPos> layer = simulate || player.IsSneaking() ? null : FindLayer(level, pos, direction);
        MultiblockEntity clicked = layer == null ? null : level.GetBlockEntity(pos) as MultiblockEntity;
        InteractionResult result = base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, simulate);
        if (result == InteractionResult.Success && layer != null)
            Fill(player, level, layer, clicked.LooseState, direction, player.GetItemInHand(hand));
        return result;
    }

    private List<BlockPos> FindLayer(Level level, BlockPos pos, Direction direction)
    {
        if (level.GetBlockState(pos).GetBlock() != Block ||
            (level.GetBlockEntity(pos) as MultiblockEntity)?.FindController() is not { Width: > 1 } controller ||
            controller.MainAxis != direction.Axis)
            return null;
        int along = direction.StepX + direction.StepY + direction.StepZ > 0 ? controller.Length : -1;
        var layer = new List<BlockPos>();
        for (int first = 0; first < controller.Width; first++)
            for (int second = 0; second < controller.Width; second++)
                layer.Add(MultiblockEntity.Locate(controller.Pos, direction.Axis, along, first, second));
        return layer.Contains(pos.Relative(direction)) ? layer : null;
    }

    private void Fill(Player player, Level level, List<BlockPos> layer, BlockState state, Direction direction,
        ItemInstance stack)
    {
        var missing = new List<BlockPos>();
        foreach (BlockPos pos in layer)
        {
            if (level.GetBlockState(pos).GetBlock() == Block)
                continue;
            if (!player.MayUseItemAt(pos, direction, stack) || !level.MayPlace(Block, pos, false, direction, null))
                return;
            missing.Add(pos);
        }

        if (!player.IsCreative() && stack.GetCount() < missing.Count)
            return;
        foreach (BlockPos pos in missing)
        {
            level.SetBlock(pos, state, Block.UpdateAll, false);
            MachineBuilders.Remember(level, player, pos, state);
            stack.Shrink(1);
        }
    }
}
