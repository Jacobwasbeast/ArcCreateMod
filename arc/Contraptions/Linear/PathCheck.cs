using System;
using System.Collections.Generic;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.Plants.Crops;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Linear;

internal static class PathCheck
{
    [ThreadStatic] private static List<Entity> t_nearby;

    internal static bool IsBlocked(ContraptionEntity entity, TranslatingContraption contraption, Direction towards)
    {
        BlockPos cell = entity.Position.ToBlockPos();
        if (AxisMath.IsPositive(towards))
            cell = cell.Relative(towards);
        return IsBlocked(entity.Level, contraption, cell, towards) ||
               IsBlockedByOthers(entity, contraption, cell, towards);
    }

    internal static bool IsBlocked(Level level, TranslatingContraption contraption, BlockPos anchor,
        Direction towards)
    {
        foreach (BlockPos local in contraption.GetLeading(level, towards))
        {
            BlockPos pos = anchor + local;
            if (!level.HasChunkAt(pos))
                return true;
            BlockState state = level.GetBlockState(pos);
            if (!state.GetMaterial().IsReplaceable() && state.GetBlock() is not CocoaBlock &&
                !contraption.PassesInto(local, state, towards) && Collision.Exists(level, pos) &&
                !IsCleared(level, contraption, local, pos, state))
                return true;
        }

        return false;
    }

    private static bool IsCleared(Level level, TranslatingContraption contraption, BlockPos local, BlockPos pos,
        BlockState state)
    {
        return contraption.Blocks.TryGetValue(local, out MovedBlock moved) &&
               ActorBehaviour.Of(moved.State) is { } behaviour && behaviour.Clears(level, pos, state);
    }

    private static bool IsBlockedByOthers(ContraptionEntity entity, TranslatingContraption contraption,
        BlockPos cell, Direction towards)
    {
        List<Entity> nearby = t_nearby ??= new List<Entity>();
        entity.Level.GetEntities(entity, entity.BoundingBox.Grow(1.0), nearby);
        bool isBlocked = false;
        foreach (Entity near in nearby)
            if (near is ContraptionEntity { Contraption: TranslatingContraption other } moving &&
                WillTouch(entity, moving) && Overlaps(entity.Level, contraption, cell, towards, other,
                    moving.Position.ToBlockPos()))
                isBlocked = true;
        nearby.Clear();
        return isBlocked;
    }

    private static bool WillTouch(ContraptionEntity entity, ContraptionEntity other)
    {
        return entity.BoundingBox.Move(entity.Xd, entity.Yd, entity.Zd)
            .Intersects(other.BoundingBox.Move(other.Xd, other.Yd, other.Zd));
    }

    private static bool Overlaps(Level level, TranslatingContraption contraption, BlockPos cell, Direction towards,
        TranslatingContraption other, BlockPos otherCell)
    {
        foreach (BlockPos local in contraption.GetLeading(level, towards))
            if (other.Blocks.ContainsKey(local + cell - otherCell))
                return true;
        return false;
    }
}
