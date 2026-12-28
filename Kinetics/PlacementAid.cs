using ArcCreate.Settings;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Kinetics;

internal static class PlacementAid
{
    private const float PitchFactor = 0.8f;
    private const float SoundRange = 16.0f;

    internal static bool IsFree(Level level, BlockPos pos)
    {
        return level.GetBlockState(pos).GetBlock().MayReplaceWithPlace(level, pos);
    }

    internal static bool MayPlace(Player player, Level level, BlockPos pos, BlockState state)
    {
        return SettingRights.MayChange(player) && IsFree(level, pos) &&
               level.MayPlace(state.GetBlock(), pos, false, Direction.UP, null);
    }

    internal static bool Place(Player player, Level level, InteractionHand hand, BlockPos pos, BlockState state)
    {
        if (!MayPlace(player, level, pos, state))
            return false;
        if (level.IsClientSide)
            return true;
        level.SetBlock(pos, state, Block.UpdateAll, false);
        SoundType sounds = state.GetBlock().GetSoundType();
        level.PlaySound(null, pos, sounds.PlaceSound, SoundSource.Blocks, (sounds.Volume + 1.0f) / 2.0f,
            sounds.Pitch * PitchFactor, SoundRange);
        if (!player.Abilities.Instabuild)
            player.GetItemInHand(hand).Shrink(1);
        return true;
    }
}
