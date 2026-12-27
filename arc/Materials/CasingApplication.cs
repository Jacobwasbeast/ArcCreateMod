using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Materials;

internal static class CasingApplication
{
    private static readonly Tag<Block> s_strippedLogs = TagRegistry.Block(new Identifier("create:stripped_logs"));

    internal static InteractionResult Use(Player player, Level level, InteractionHand hand, HitResult hit)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (held.GetItem() != CreateMod.AndesiteAlloy || player.IsSpectator() || !player.Abilities.MayBuild)
            return InteractionResult.Pass;
        BlockPos pos = hit.AsBlockPos;
        BlockState state = level.GetBlockState(pos);
        if (!s_strippedLogs.Contains(state.GetBlock()))
            return InteractionResult.Pass;
        if (level.IsClientSide)
            return InteractionResult.Success;
        BlockState casing = CreateMod.AndesiteCasing.DefaultBlockState;
        level.SetBlock(pos, casing, Block.UpdateAll, false);
        SoundType sound = CreateMod.AndesiteCasing.GetSoundType();
        level.PlaySound(null, pos, sound.PlaceSound, ConsolesForever.Sounds.SoundSource.Blocks, sound.Volume,
            sound.Pitch, 16.0f);
        if (!player.Abilities.Instabuild)
            held.Shrink(1);
        return InteractionResult.Success;
    }
}
