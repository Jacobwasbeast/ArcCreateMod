using System;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Tools;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Decoration.Copper;

internal static class CopperCare
{
    private const float SoundRange = 16.0f;
    private const int FewestSparks = 3;
    private const int SparkSpread = 3;
    private const double FaceDistance = 0.55;

    private static readonly CareLook s_waxing = new(SoundType.HoneyBlock.PlaceSound, 0.91f, 0.55f, 0.08f);
    private static readonly CareLook s_unwaxing = new(SoundType.Metal.HitSound, 1.0f, 0.9f, 1.0f);
    private static readonly CareLook s_scraping = new(SoundType.Metal.HitSound, 0.36f, 0.68f, 0.57f);

    internal static InteractionResult Use(Player player, Level level, InteractionHand hand, HitResult hit)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (held.IsEmpty() || player.IsSpectator() || !player.Abilities.MayBuild)
            return InteractionResult.Pass;
        if (held.GetItem() == Items.Honeycomb)
            return Wax(player, level, held, hit.AsBlockPos);
        return held.GetItem() is AxeItem ? Scrape(player, level, held, hit.AsBlockPos) : InteractionResult.Pass;
    }

    private static InteractionResult Wax(Player player, Level level, ItemInstance held, BlockPos pos)
    {
        BlockState waxed = CopperAging.FindWaxed(level.GetBlockState(pos));
        if (waxed == null)
            return InteractionResult.Pass;
        if (level.IsClientSide)
            return InteractionResult.Success;
        Change(level, pos, waxed, s_waxing);
        if (!player.Abilities.Instabuild)
            held.Shrink(1);
        return InteractionResult.Success;
    }

    private static InteractionResult Scrape(Player player, Level level, ItemInstance held, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        BlockState younger = CopperAging.FindYounger(state);
        BlockState cleaned = younger ?? CopperAging.FindBare(state);
        if (cleaned == null)
            return InteractionResult.Pass;
        if (level.IsClientSide)
            return InteractionResult.Success;
        Change(level, pos, cleaned, younger == null ? s_unwaxing : s_scraping);
        held.HurtAndBreak(1, player);
        return InteractionResult.Success;
    }

    private static void Change(Level level, BlockPos pos, BlockState state, CareLook look)
    {
        level.SetBlock(pos, state, Block.UpdateAll, false);
        level.PlaySound(null, pos, look.Sound, SoundSource.Blocks, 1.0f, 1.0f, SoundRange);
        foreach (Direction face in Direction.Values)
        {
            for (int left = FewestSparks + level.Random.NextInt(SparkSpread); left > 0; left--)
                ShowSpark(level, pos, face, look);
        }
    }

    private static void ShowSpark(Level level, BlockPos pos, Direction face, CareLook look)
    {
        level.SendParticles(ParticleType.ParticleRedDust, PlaceSpark(pos.X, face.StepX, level.Random),
            PlaceSpark(pos.Y, face.StepY, level.Random), PlaceSpark(pos.Z, face.StepZ, level.Random), 0, look.Red,
            look.Green, look.Blue, 1.0, Array.Empty<int>());
    }

    private static double PlaceSpark(int origin, int step, Random random)
    {
        return origin + 0.5 + (step == 0 ? random.NextDouble() - 0.5 : step * FaceDistance);
    }
}
