using System;
using System.Collections.Generic;
using ArcCreate.Kinetics;
using ArcCreate.Relays;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Belts;

internal static class BeltChain
{
    private const int ShortestLength = 2;
    private const float PlaceVolume = 0.5f;
    private const float SoundRange = 16.0f;

    internal static bool Link(Level level, BlockPos pos)
    {
        var path = new BeltPath(level.GetBlockState(pos));
        BlockPos start = pos;
        for (int i = 0; i < KineticSettings.LongestBelt.Value && !IsPart(level, start, path, BeltPart.Start); i++)
            start -= path.Step;
        var segments = new List<BeltBlockEntity>();
        BlockPos at = start;
        for (int i = 0; i < KineticSettings.LongestBelt.Value; i++, at += path.Step)
        {
            if (!level.HasChunkAt(at))
                return false;
            if (!IsPart(level, at, path, null) || level.GetBlockEntity(at) is not BeltBlockEntity segment)
                break;
            segments.Add(segment);
            if (IsPart(level, at, path, BeltPart.End))
                return LinkAll(segments);
        }

        level.DestroyBlock(pos, true);
        return false;
    }

    internal static void Dismantle(Level level, BeltBlockEntity removed, BlockState state)
    {
        removed.Path = new BeltPath(state);
        if (!removed.IsLinked)
            return;
        var segments = new List<BeltBlockEntity>();
        for (int i = 0; i < removed.Length; i++)
        {
            BlockPos pos = removed.GetSegmentPos(i);
            if (level.HasChunkAt(pos) && level.GetBlockEntity(pos) is BeltBlockEntity segment)
                segments.Add(segment);
        }

        foreach (BeltBlockEntity segment in segments)
            segment.Unlink();
        foreach (BeltBlockEntity segment in segments)
            if (segment != removed)
                Collapse(level, segment.Pos);
    }

    internal static bool CanBuild(Level level, BlockPos first, BlockPos second)
    {
        int longest = KineticSettings.LongestBelt.Value;
        if (first == second || first.DistSqr(second) >= longest * longest ||
            !IsShaft(level, first) || !IsShaft(level, second))
            return false;
        DirectionAxis axis = AxisOf(level.GetBlockState(first));
        BlockPos offset = second - first;
        if (axis != AxisOf(level.GetBlockState(second)) || !IsStraight(axis, offset))
            return false;
        if (level.GetBlockEntity(first) is not KineticBlockEntity from ||
            level.GetBlockEntity(second) is not KineticBlockEntity to ||
            from.TheoreticalSpeed * to.TheoreticalSpeed < 0.0f)
            return false;
        BlockPos step = StepOf(offset);
        for (BlockPos pos = first + step; pos != second; pos += step)
        {
            BlockState state = level.GetBlockState(pos);
            if (IsShaft(state) && AxisOf(state) == axis)
                continue;
            if (!state.GetBlock().MayReplaceWithPlace(level, pos))
                return false;
        }

        return true;
    }

    internal static void Build(Level level, BlockPos first, BlockPos second)
    {
        DirectionAxis axis = AxisOf(level.GetBlockState(first));
        BlockPos offset = second - first;
        BlockPos step = StepOf(offset);
        BeltSlope slope = FindSlope(axis, offset);
        BlockState belt = CreateMod.Belt.DefaultBlockState
            .SetValue(HorizontalKineticBlock.FacingProperty, FindFacing(axis, offset)).SetValue(BeltBlock.Slope, slope);
        for (BlockPos pos = first;; pos += step)
        {
            BeltPart part = pos == first ? BeltPart.Start
                : pos == second ? BeltPart.End
                : IsShaft(level, pos) ? BeltPart.Pulley
                : BeltPart.Middle;
            level.SetBlock(pos, belt.SetValue(BeltBlock.Part, part), Block.UpdateAll, false);
            if (pos == second)
                break;
        }

        level.PlaySound(null, (first.X + second.X + 1) / 2.0, (first.Y + second.Y + 1) / 2.0,
            (first.Z + second.Z + 1) / 2.0, SoundEvents.ClothPlace, SoundSource.Blocks, PlaceVolume, 1.0f, SoundRange);
    }

    internal static bool IsShaft(Level level, BlockPos pos)
    {
        return level.HasChunkAt(pos) && IsShaft(level.GetBlockState(pos));
    }

    internal static DirectionAxis AxisOf(BlockState shaft)
    {
        return ((KineticBlock)shaft.GetBlock()).GetRotationAxis(shaft);
    }

    internal static bool IsStraight(DirectionAxis axis, BlockPos offset)
    {
        if (AxisMath.Along(axis, offset) != 0)
            return false;
        int x = Math.Abs(offset.X);
        int y = Math.Abs(offset.Y);
        int z = Math.Abs(offset.Z);
        int same = (x == y ? 1 : 0) + (y == z ? 1 : 0) + (z == x ? 1 : 0);
        return same == 1 && !(axis == DirectionAxis.Y && x != 0 && z != 0);
    }

    private static bool IsShaft(BlockState state) => state.GetBlock() is ShaftBlock { Cog: CogSize.None };

    private static BlockPos StepOf(BlockPos offset)
    {
        return new BlockPos(Math.Sign(offset.X), Math.Sign(offset.Y), Math.Sign(offset.Z));
    }

    private static BeltSlope FindSlope(DirectionAxis axis, BlockPos offset)
    {
        if (axis == DirectionAxis.Y)
            return BeltSlope.Sideways;
        if (offset.Y == 0)
            return BeltSlope.Horizontal;
        if (offset.X == 0 && offset.Z == 0)
            return BeltSlope.Vertical;
        return offset.Y > 0 ? BeltSlope.Upward : BeltSlope.Downward;
    }

    private static Direction FindFacing(DirectionAxis axis, BlockPos offset)
    {
        if (offset.X != 0)
            return offset.X > 0 ? Direction.East : Direction.West;
        if (offset.Z != 0)
            return offset.Z > 0 ? Direction.South : Direction.North;
        if (axis == DirectionAxis.X)
            return offset.Y > 0 ? Direction.South : Direction.North;
        return offset.Y > 0 ? Direction.East : Direction.West;
    }

    private static bool IsPart(Level level, BlockPos pos, BeltPath path, BeltPart part)
    {
        BlockState state = level.GetBlockState(pos);
        return BeltBlock.IsBelt(state) && HorizontalKineticBlock.FacingOf(state) == path.Facing &&
               BeltBlock.SlopeOf(state) == path.Slope && (part == null || BeltBlock.PartOf(state) == part);
    }

    private static bool LinkAll(List<BeltBlockEntity> segments)
    {
        if (segments.Count < ShortestLength)
        {
            segments[0].Level.DestroyBlock(segments[0].Pos, true);
            return false;
        }

        for (int i = 0; i < segments.Count; i++)
            segments[i].Link(i, segments.Count);
        return true;
    }

    private static void Collapse(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        if (!BeltBlock.IsBelt(state))
            return;
        BlockState left = BeltBlock.HasPulley(state)
            ? CreateMod.Shaft.GetState(((KineticBlock)state.GetBlock()).GetRotationAxis(state))
            : Blocks.Air.DefaultBlockState;
        level.SetBlock(pos, left, Block.UpdateAll, false);
        level.LevelEvent(LevelEvent.ParticlesDestroyBlock, pos, Block.GetStateId(state));
    }
}
