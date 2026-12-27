using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Fluids.Tanks;

public sealed class TankItem : BlockItem
{
    public TankItem(TankBlock block) : base(block)
    {
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        TankBlockEntity tank = simulate || player.IsSneaking() || direction.Axis != DirectionAxis.Y ||
                               level.GetBlockState(pos).GetBlock() != Block
            ? null
            : TankBlock.Find(level, pos);
        int layer = pos.Y + direction.StepY;
        InteractionResult result = base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, simulate);
        if (result == InteractionResult.Success && tank is { Width: > 1 } &&
            layer == (direction == Direction.UP ? tank.Pos.Y + tank.Height : tank.Pos.Y - 1))
            FillLayer(player, level, tank, layer, direction, player.GetItemInHand(hand));
        return result;
    }

    private void FillLayer(Player player, Level level, TankBlockEntity tank, int layer, Direction direction,
        ItemInstance stack)
    {
        var missing = new List<BlockPos>();
        for (int x = 0; x < tank.Width; x++)
            for (int z = 0; z < tank.Width; z++)
            {
                BlockPos pos = new(tank.Pos.X + x, layer, tank.Pos.Z + z);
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
            level.SetBlock(pos, Block.DefaultBlockState, Block.UpdateAll, false);
            stack.Shrink(1);
        }
    }
}
