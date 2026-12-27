using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Items.Tools;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Deployers;

internal static class DeployerBucket
{
    private const float SoundRange = 16.0f;

    internal static ItemInstance Use(DeployerPlayer player, BucketItem bucket, ItemInstance held,
        in DeployerClick click)
    {
        Level level = player.Level;
        if (bucket.Block == Blocks.Air)
            return Fill(player, bucket, held, click.Pos);
        bool isEmptied = bucket.EmptyBucket(null, level, click.Pos, held) ||
                         bucket.EmptyBucket(null, level, click.Pos.Relative(click.Face), held);
        return isEmptied ? new ItemInstance(Items.Bucket) : held;
    }

    private static ItemInstance Fill(DeployerPlayer player, BucketItem bucket, ItemInstance held, BlockPos pos)
    {
        Level level = player.Level;
        BlockState liquid = level.GetLiquidBlockState(pos);
        Material material = liquid.GetMaterial();
        if (!material.IsLiquid() || liquid.GetValue(LiquidBlock.Level) != 0)
            return held;
        if (level.GetBlockState(pos).GetMaterial().IsLiquid())
            level.SetBlock(pos, Blocks.Air.DefaultBlockState, Block.UpdateAll | Block.UpdateImmediate, false);
        else
            level.SetExtraBlock(pos, Blocks.Air.DefaultBlockState, Block.UpdateAll | Block.UpdateImmediate, false);
        bool isLava = material == Material.Lava;
        level.PlaySound(null, pos, isLava ? SoundEvents.BucketFillLava : SoundEvents.BucketFill, SoundSource.Blocks,
            1.0f, 1.0f, SoundRange);
        return bucket.CreateResultItem(held, player, isLava ? Items.LavaBucket : Items.WaterBucket, null);
    }
}
