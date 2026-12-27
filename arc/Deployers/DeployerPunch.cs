using System.Collections.Generic;
using ArcCreate.Breaking;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Deployers;

internal static class DeployerPunch
{
    private const float Strength = 16.0f / 5.0f;
    private const float Volume = 0.25f;
    private const float SoundRange = 16.0f;

    internal static void Hit(DeployerPlayer player, DeployerHand hand, in DeployerClick click)
    {
        Level level = player.Level;
        if (!level.MayInteract(player, click.Pos, click.State.GetBlock()))
            return;
        if (!click.IsOnBlock)
        {
            hand.StopPunching(level);
            return;
        }

        if (level.ExtinguishFire(null, click.Pos, click.Face))
            return;
        click.State.GetBlock().Attack(level, click.Pos, player);
        if (player.GetMainHandItem().IsEmpty())
            return;
        level.PlaySound(null, click.Pos, click.State.GetBlock().GetSoundType().HitSound, SoundSource.Neutral, Volume,
            1.0f, SoundRange);
        if (hand.Punch(level, click.Pos, click.State.GetDestroyProgress(player, level, click.Pos) * Strength))
            Break(player, click.Pos);
    }

    private static void Break(DeployerPlayer player, BlockPos pos)
    {
        List<ItemInstance> drops = BlockDrops.Begin();
        try
        {
            player.GameMode.DestroyBlock(pos);
        }
        finally
        {
            BlockDrops.End();
            player.Keep(drops);
        }
    }
}
