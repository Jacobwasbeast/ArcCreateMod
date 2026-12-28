using System;
using ArcCreate.Advancements;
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
    private const int MostExtended = 12;

    internal static bool IsWanted(Player player, Level level, BlockPos pos, Block block)
    {
        return !player.IsSneaking() && level.GetBlockState(pos).GetBlock() == block;
    }

    internal static InteractionResult Place(Player player, Level level, BlockPos pos, InteractionHand hand,
        BlockState placed, DirectionAxis except, (float X, float Y, float Z) hit, bool simulate)
    {
        return FindSide(except, hit, CanFill) is { } side
            ? PlaceCopy(player, level, placed, pos.Relative(side), side, hand, simulate)
            : InteractionResult.Fail;

        bool CanFill(Direction towards)
        {
            BlockPos beside = pos.Relative(towards);
            return level.GetBlockState(beside).GetBlock().MayReplaceWithPlace(level, beside);
        }
    }

    internal static InteractionResult Extend(Player player, Level level, BlockPos pos, InteractionHand hand,
        Func<BlockState, DirectionAxis> findAxis, (float X, float Y, float Z) hit, bool simulate)
    {
        BlockState state = level.GetBlockState(pos);
        DirectionAxis axis = findAxis(state);
        Direction near = AxisMath.Positive(axis);
        if (Reach(near, hit) < 0.0f)
            near = near.GetOpposite();
        BlockPos? end = FindEnd(level, pos, near, state.GetBlock(), findAxis);
        if (end == null)
        {
            near = near.GetOpposite();
            end = FindEnd(level, pos, near, state.GetBlock(), findAxis);
        }

        return end is BlockPos place
            ? PlaceCopy(player, level, state, place, near, hand, simulate)
            : InteractionResult.Fail;
    }

    private static BlockPos? FindEnd(Level level, BlockPos pos, Direction towards, Block block,
        Func<BlockState, DirectionAxis> findAxis)
    {
        for (int i = 0; i < MostExtended; i++)
        {
            pos = pos.Relative(towards);
            BlockState state = level.GetBlockState(pos);
            if (state.GetBlock() != block || findAxis(state) != towards.Axis)
                return state.GetBlock().MayReplaceWithPlace(level, pos) ? pos : null;
        }

        return null;
    }

    private static InteractionResult PlaceCopy(Player player, Level level, BlockState state, BlockPos place,
        Direction side, InteractionHand hand, bool simulate)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (!player.MayUseItemAt(place, side, held) ||
            !level.MayPlace(state.GetBlock(), place, false, side, null))
            return InteractionResult.Fail;
        if (simulate)
            return InteractionResult.Success;
        if (!level.SetBlock(place, state, Block.UpdateAll | Block.UpdateImmediate, false))
            return InteractionResult.Fail;
        state.GetBlock().SetPlacedBy(level, place, state, player, held);
        MachineBuilders.Remember(level, player, place, state);
        SoundType sounds = state.GetBlock().GetSoundType();
        level.PlaySound(player, place, sounds.PlaceSound, SoundSource.Blocks, (sounds.Volume + 1.0f) * Middle,
            sounds.Pitch * PitchFactor, SoundRange);
        player.Swing(hand);
        held.Shrink(1);
        return InteractionResult.Success;
    }

    internal static Direction FindSide(DirectionAxis except, (float X, float Y, float Z) hit,
        Predicate<Direction> accepts)
    {
        Direction best = null;
        float furthest = float.MinValue;
        foreach (Direction side in Direction.Values)
        {
            float reach = Reach(side, hit);
            if (side.Axis == except || reach <= furthest || !accepts(side))
                continue;
            best = side;
            furthest = reach;
        }

        return best;
    }

    private static float Reach(Direction side, (float X, float Y, float Z) hit)
    {
        return side.StepX * (hit.X - Middle) + side.StepY * (hit.Y - Middle) + side.StepZ * (hit.Z - Middle);
    }
}
