using System.Collections.Generic;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Advancements;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Server.Levels;
using ConsolesForever.Server.Players;

namespace ArcCreate.Contraptions.Glue;

internal static class GluePackets
{
    internal const int LongestArea = 24;

    private const int GluePerArea = 1;
    private const double UseReach = 8.0;
    private const double RemoveReach = 32.0;
    private const float Volume = 0.5f;
    private const float RemovePitch = 0.5f;

    internal static Identifier Area { get; } = new(CreateMod.Id, "glue_area");
    internal static Identifier Removal { get; } = new(CreateMod.Id, "glue_removal");
    internal static Identifier Effect { get; } = new(CreateMod.Id, "glue_effect");

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Area,
            (server, player, handler, buffer, sender) => Spread(player, buffer.ReadBlockPos(), buffer.ReadBlockPos()));
        ServerPlayNetworking.RegisterGlobalReceiver(Removal,
            (server, player, handler, buffer, sender) => Remove(player, buffer.ReadVarInt(), buffer.ReadBlockPos()));
    }

    internal static bool IsTooFar(BlockPos from, BlockPos to)
    {
        BlockPos offset = to - from;
        return offset.X * offset.X + offset.Y * offset.Y + offset.Z * offset.Z >= LongestArea * LongestArea;
    }

    internal static void SendEffect(Level level, BlockPos pos, Direction side)
    {
        foreach (ServerPlayer player in PlayerLookup.Tracking((ServerLevel)level, pos))
            ServerPlayNetworking.Send(player, Effect,
                PacketByteBufs.Create().WriteBlockPos(pos).WriteVarInt(side.Data3D));
    }

    private static void Spread(ServerPlayer player, BlockPos from, BlockPos to)
    {
        if (!player.MayBuild() || !IsNear(player, to, UseReach) || IsTooFar(from, to) ||
            !player.Level.HasChunkAt(from) || !SuperGlueItem.IsHeldBy(player) ||
            !SuperGlueItem.HasEnough(player, GluePerArea))
            return;
        HashSet<BlockPos> group = GlueGroup.Find(player.Level, from, to, false);
        if (group == null || !group.Contains(to))
            return;
        SuperGlueItem.Spend(player, GluePerArea);
        BoundingBox area = BoundingBox.CreateProper(from.X, from.Y, from.Z, to.X, to.Y, to.Z);
        var glue = new SuperGlueEntity(player.Level, new BlockPos(area.X0, area.Y0, area.Z0),
            new BlockPos(area.X1, area.Y1, area.Z1));
        player.Level.AddEntity(glue);
        AndesiteAdvancements.SuperGlue.AwardTo(player);
        GlueEffects.CoverEdges(glue);
    }

    private static void Remove(ServerPlayer player, int id, BlockPos heard)
    {
        if (!player.MayBuild() || player.Level.GetEntity(id) is not SuperGlueEntity glue ||
            player.DistanceToSqr(glue) > RemoveReach * RemoveReach || !SuperGlueItem.IsHeldBy(player))
            return;
        GlueEffects.PlaySlime(player.Level, heard, Volume, RemovePitch);
        GlueEffects.CoverEdges(glue);
        glue.Remove();
    }

    private static bool IsNear(ServerPlayer player, BlockPos pos, double reach)
    {
        return player.DistanceToSqr(pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5) < reach * reach;
    }
}
