using System.Collections.Generic;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Relays.Encased;

internal static class Encasings
{
    private const float PitchFactor = 0.8f;
    private const float SoundRange = 16.0f;

    private static readonly Dictionary<(Block Bare, Item Casing), IEncased> s_encased = new();

    internal static void Add(Block bare, Block casing, IEncased encased)
    {
        s_encased.Add((bare, Item.ByBlock(casing)), encased);
    }

    internal static Block Find(Block bare, Block casing) => (Block)s_encased[(bare, Item.ByBlock(casing))];

    internal static InteractionResult Use(Player player, Level level, InteractionHand hand, HitResult hit)
    {
        if (player.IsSneaking() || player.IsSpectator() || !player.Abilities.MayBuild)
            return InteractionResult.Pass;
        BlockPos pos = hit.AsBlockPos;
        BlockState bare = level.GetBlockState(pos);
        if (!s_encased.TryGetValue((bare.GetBlock(), player.GetItemInHand(hand).GetItem()), out IEncased encased) ||
            level.GetBlockEntity(pos) is not KineticBlockEntity entity)
            return InteractionResult.Pass;
        if (level.IsClientSide)
            return InteractionResult.Success;
        BlockState state = encased.GetEncased(level, pos, bare);
        entity.Reorient(state);
        SoundType sounds = state.GetBlock().GetSoundType();
        level.PlaySound(null, pos, sounds.PlaceSound, SoundSource.Blocks, (sounds.Volume + 1.0f) / 2.0f,
            sounds.Pitch * PitchFactor, SoundRange);
        return InteractionResult.Success;
    }

    internal static void Strip(Level level, BlockPos pos, BlockState state, BlockState bare)
    {
        if (level.GetBlockEntity(pos) is not KineticBlockEntity entity)
            return;
        level.LevelEvent(LevelEvent.ParticlesDestroyBlock, pos, Block.GetStateId(state));
        entity.Reorient(bare);
    }
}
