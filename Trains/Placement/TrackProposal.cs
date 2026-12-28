using ArcCreate.Decoration.Metalwork;
using ArcCreate.Logistics;
using ArcCreate.Trains.Tracks;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Trains.Placement;

internal static class TrackProposal
{
    internal static (BlockPos Pos, BlockState State)? FindTarget(Player player, Level level, HitResult hit)
    {
        BlockPos pos = hit.AsBlockPos;
        BlockState state = level.GetBlockState(pos);
        if (TrackBlock.Is(state))
            return (pos, state);
        if (!state.GetBlock().MayReplaceWithPlace(level, pos) && !state.GetMaterial().IsReplaceable())
            pos = pos.Relative(hit.Direction);
        state = level.GetBlockState(pos);
        if (TrackBlock.Is(state))
            return (pos, state);
        return CreateTracks.Track.MayPlace(level, pos) ? (pos, TrackBlock.FindPlacement(level, pos, player)) : null;
    }

    internal static TrackPlan Make(Player player, Level level, TrackStart start, BlockPos pos, BlockState state,
        bool isWidest)
    {
        ItemInstance offhand = player.GetOffhandItem();
        var first = new TrackRun(start, level.GetBlockState(start.Pos));
        var second = new TrackRun(TrackStart.Find(pos, state, TrackBlock.LookOf(player)), state);
        bool isTilted = JointTrackBlockEntity.At(level, pos)?.Tilt.Angle != null;
        TrackPlan plan = TrackPlanner.Plan(first, second, isTilted,
            offhand.GetItem() == Item.ByBlock(CreateMetalwork.Girder), isWidest);
        if (!plan.IsValid)
            return plan;
        plan.Tracks = TrackLayer.Count(level, plan);
        Block pavement = FindPavement(level, start.Pos, offhand);
        plan.Pavement = pavement == null ? 0 : TrackPaver.Pave(level, plan, pavement, false);
        if (!PlayerSupply.Has(player, CreateTracks.TrackItem, plan.Tracks))
            plan.Refuse(TrackPlan.NotEnoughTracks);
        else if (plan.Pavement > 0 && !PlayerSupply.Has(player, offhand.GetItem(), plan.Pavement))
            plan.Refuse(TrackPlan.NotEnoughPavement);
        return plan;
    }

    internal static void Build(Player player, Level level, TrackPlan plan)
    {
        ItemInstance offhand = player.GetOffhandItem();
        if (FindPavement(level, plan.First.Pos, offhand) is { } pavement)
        {
            TrackPaver.Pave(level, plan, pavement, true);
            PlayerSupply.Take(player, offhand.GetItem(), plan.Pavement);
        }

        TrackLayer.Lay(level, plan);
        PlayerSupply.Take(player, CreateTracks.TrackItem, plan.Tracks);
    }

    private static Block FindPavement(Level level, BlockPos pos, ItemInstance offhand)
    {
        return !offhand.IsEmpty() && TrackPaver.IsPavement(level, pos, offhand)
            ? ((BlockItem)offhand.GetItem()).Block
            : null;
    }
}
