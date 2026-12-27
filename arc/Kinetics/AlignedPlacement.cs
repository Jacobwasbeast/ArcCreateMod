using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Kinetics;

internal static class AlignedPlacement
{
    private const float Middle = 0.5f;
    private const float PitchFactor = 0.8f;
    private const float SoundRange = 16.0f;

    internal static bool IsWanted(Player player, Level level, BlockPos pos, Block block)
    {
        return !player.IsSneaking() && level.GetBlockState(pos).GetBlock() == block;
    }

    internal static InteractionResult Place(Player player, Level level, BlockPos pos, InteractionHand hand,
        DirectionAxis except, (float X, float Y, float Z) hit, bool simulate)
    {
        BlockState state = level.GetBlockState(pos);
        if (FindSide(level, pos, except, hit) is not { } side)
            return InteractionResult.Fail;
        BlockPos place = pos.Relative(side);
        ItemInstance held = player.GetItemInHand(hand);
        if (!player.MayUseItemAt(place, side, held) ||
            !level.MayPlace(state.GetBlock(), place, false, side, null))
            return InteractionResult.Fail;
        if (simulate)
            return InteractionResult.Success;
        if (!level.SetBlock(place, state, Block.UpdateAll | Block.UpdateImmediate, false))
            return InteractionResult.Fail;
        state.GetBlock().SetPlacedBy(level, place, state, player, held);
        SoundType sounds = state.GetBlock().GetSoundType();
        level.PlaySound(player, place, sounds.PlaceSound, SoundSource.Blocks, (sounds.Volume + 1.0f) * Middle,
            sounds.Pitch * PitchFactor, SoundRange);
        player.Swing(hand);
        held.Shrink(1);
        return InteractionResult.Success;
    }

    private static Direction FindSide(Level level, BlockPos pos, DirectionAxis except,
        (float X, float Y, float Z) hit)
    {
        Direction best = null;
        float furthest = float.MinValue;
        foreach (Direction side in Direction.Values)
        {
            float reach = side.StepX * (hit.X - Middle) + side.StepY * (hit.Y - Middle) +
                          side.StepZ * (hit.Z - Middle);
            BlockPos beside = pos.Relative(side);
            if (side.Axis == except || reach <= furthest ||
                !level.GetBlockState(beside).GetBlock().MayReplaceWithPlace(level, beside))
                continue;
            best = side;
            furthest = reach;
        }

        return best;
    }
}
