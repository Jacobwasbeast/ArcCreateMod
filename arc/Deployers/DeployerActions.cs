using ArcCreate.Belts;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Items.Tools;
using ConsolesForever.Levels;

namespace ArcCreate.Deployers;

internal static class DeployerActions
{
    internal static bool IsUseful(ItemInstance held, Level level, BlockPos target, Direction facing)
    {
        BlockState state = level.GetBlockState(target);
        if (held.GetItem() is BlockItem item && item.Block == state.GetBlock())
            return false;
        if (held.GetItem() is BucketItem bucket && bucket.Block != Blocks.Air &&
            state.GetMaterial() == bucket.Block.Material)
            return false;
        return held.IsEmpty() || facing != Direction.Down || !IsCarrier(level, target);
    }

    internal static bool IsCarrier(Level level, BlockPos pos) => level.GetBlockEntity(pos) is IItemCarrier;

    internal static void Activate(Level level, DeployerHand hand, Vec3 center, BlockPos target, Direction facing,
        Direction front, DeployerMode mode)
    {
        var click = new DeployerClick(level, center, target, facing);
        DeployerPlayer player = DeployerPlayer.For(level);
        player.Take(hand, click.Origin, facing, front);
        try
        {
            if (DeployerEntityUse.TryActivate(player, hand, target, mode))
                return;
            if (mode == DeployerMode.Punch)
                DeployerPunch.Hit(player, hand, click);
            else
                DeployerUse.Click(player, hand, click);
        }
        finally
        {
            player.Return(hand);
        }
    }
}
