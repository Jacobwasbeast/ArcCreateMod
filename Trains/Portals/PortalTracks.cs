using System;
using System.Collections.Generic;
using ArcCreate.Notices;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Tracks;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Trains.Portals;

internal static class PortalTracks
{
    private const double NoticeRange = 10.0;
    private const string MissingKey = "arccreate.portal_track.missing";
    private const string BlockedKey = "arccreate.portal_track.blocked";

    private static readonly Dictionary<Block, Func<Level, BlockPos, Direction, PortalExit?>> s_finders = new();

    internal static void Register(Block portal, Func<Level, BlockPos, Direction, PortalExit?> findExit)
    {
        s_finders[portal] = findExit;
    }

    internal static bool IsPortal(BlockState state) => s_finders.ContainsKey(state.GetBlock());

    internal static void Connect(Level level, BlockPos pos, TrackShape shape)
    {
        if (shape != TrackShape.AlongX && shape != TrackShape.AlongZ)
            return;
        Direction facing = shape.Axes[0].GetNearest();
        if (!Connect(level, pos, facing))
            Connect(level, pos, facing.GetOpposite());
    }

    private static bool Connect(Level level, BlockPos pos, Direction facing)
    {
        BlockPos portal = pos.Relative(facing);
        if (!s_finders.TryGetValue(level.GetBlockState(portal).GetBlock(), out var findExit))
            return false;
        if (findExit(level, portal, facing) is not { } exit)
            Refuse(level, pos, MissingKey);
        else if (!IsFree(exit, new FarTrack(pos, Railway.GetDimension(level))))
            Refuse(level, pos, BlockedKey, Phrase.Print(exit.Pos.X), Phrase.Print(exit.Pos.Y),
                Phrase.Print(exit.Pos.Z));
        else
            Join(level, pos, facing, exit);
        return true;
    }

    private static bool IsFree(PortalExit exit, FarTrack near)
    {
        return exit.Level.GetBlockState(exit.Pos).GetMaterial().IsReplaceable() ||
               JointTrackBlockEntity.At(exit.Level, exit.Pos)?.Bound == near;
    }

    private static void Join(Level level, BlockPos pos, Direction facing, PortalExit exit)
    {
        JointTrackBlockEntity.Bind(exit.Level, exit.Pos, exit.Facing,
            new FarTrack(pos, Railway.GetDimension(level)));
        TrackPropagator.Change(level, pos, () => JointTrackBlockEntity.Bind(level, pos, facing,
            new FarTrack(exit.Pos, Railway.GetDimension(exit.Level))));
    }

    private static void Refuse(Level level, BlockPos pos, string key, params string[] arguments)
    {
        level.DestroyBlock(pos, true);
        if (level.GetNearestPlayer(pos.X, pos.Y, pos.Z, NoticeRange, false, NoticeRange) is { } player)
            PlayerNotice.Tell(player, key, arguments);
    }
}
