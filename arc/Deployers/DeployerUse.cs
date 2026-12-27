using System.Collections.Generic;
using Arc.Api.Event.Player;
using ArcCreate.Breaking;
using ArcCreate.Sandpaper;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Items.Food;
using ConsolesForever.Items.Tools;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Deployers;

internal static class DeployerUse
{
    private const float SandingVolume = 0.25f;
    private const float SoundRange = 16.0f;

    internal static void Click(DeployerPlayer player, DeployerHand hand, in DeployerClick click)
    {
        if (click.IsOnBlock && (UseBlockCallback.Event.Invoker()(player, player.Level, InteractionHand.MainHand,
                click.Hit) != InteractionResult.Pass || UseBlock(player, click)))
            return;
        ItemInstance held = player.GetMainHandItem();
        if (held.IsEmpty() || UseOnBlock(player, held, click) || held.GetItem() == Items.EnderPearl ||
            held.GetItem() is FoodItem || DeployerEntityUse.IsDrink(held))
            return;
        if (held.GetItem() is BucketItem bucket)
            player.SetItemInHand(InteractionHand.MainHand, DeployerBucket.Use(player, bucket, held, click));
        else if (held.GetItem() is SandpaperItem sandpaper)
            Polish(player, hand, held, sandpaper, click);
        else
            UseInAir(player, held);
    }

    private static bool UseBlock(DeployerPlayer player, in DeployerClick click)
    {
        List<ItemInstance> drops = BlockDrops.Begin();
        try
        {
            return click.State.GetBlock().Use(player.Level, click.Pos, click.State, player, InteractionHand.MainHand,
                click.Face, click.X, click.Y, click.Z, false);
        }
        finally
        {
            BlockDrops.End();
            player.Keep(drops);
        }
    }

    private static bool UseOnBlock(DeployerPlayer player, ItemInstance held, in DeployerClick click)
    {
        BlockPos pos = click.Pos;
        Direction face = click.Face;
        if (held.GetItem() is FlintAndSteelItem)
        {
            if (click.State.GetBlock() == Blocks.Air)
                pos = pos.Relative(face.GetOpposite());
            else
                face = Direction.UP;
        }

        return held.UseOn(player, player.Level, pos, InteractionHand.MainHand, face, click.X, click.Y, click.Z,
            false) == InteractionResult.Success;
    }

    private static void Polish(DeployerPlayer player, DeployerHand hand, ItemInstance held, SandpaperItem sandpaper,
        in DeployerClick click)
    {
        Level level = player.Level;
        if (!sandpaper.PolishDropped(level, player, held, click.Location))
            return;
        hand.Used = SandpaperItem.GetPolished(held);
        level.PlaySound(null, click.Pos, CreateMod.SandingSound, SoundSource.Blocks, SandingVolume, 1.0f, SoundRange);
        player.SetItemInHand(InteractionHand.MainHand, held.FinishUsingItem(level, player));
    }

    private static void UseInAir(DeployerPlayer player, ItemInstance held)
    {
        ItemInstance left = held.Use(player.Level, player, InteractionHand.MainHand).Object;
        if (player.IsUsingItem())
            left = left.FinishUsingItem(player.Level, player);
        player.SetItemInHand(InteractionHand.MainHand, left);
        player.StopUsingItem();
    }
}
