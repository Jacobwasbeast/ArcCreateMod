using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Settings;
using ArcCreate.Trains.Tracks;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Server.Players;

namespace ArcCreate.Trains.Targets;

internal static class TargetPackets
{
    internal static Identifier Pick { get; } = new(CreateMod.Id, "track_pick");

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Pick, (server, player, handler, buffer, sender) =>
            Select(player, Read(buffer)));
    }

    internal static PacketByteBuf Write(TrackPick pick)
    {
        return PacketByteBufs.Create().WriteBlockPos(pick.Pos).WriteBoolean(pick.IsForward)
            .WriteBlockPos(pick.CurveTarget ?? pick.Pos).WriteVarInt(pick.Segment);
    }

    internal static TrackPick Read(PacketByteBuf buffer)
    {
        BlockPos pos = buffer.ReadBlockPos();
        bool isForward = buffer.ReadBoolean();
        BlockPos target = buffer.ReadBlockPos();
        return new TrackPick(pos, isForward, target.Equals(pos) ? null : target, buffer.ReadVarInt());
    }

    private static void Select(ServerPlayer player, TrackPick pick)
    {
        ItemInstance held = player.GetMainHandItem();
        if (!SettingRights.MayChange(player) || held.GetItem() is not TargetItem item ||
            pick.Pos.DistSqr(player.X, player.Y, player.Z) > TargetItem.CurveRange * TargetItem.CurveRange ||
            pick.CurveTarget is not { } target ||
            JointTrackBlockEntity.At(player.Level, pick.Pos)?.FindCurve(target) is not { } curve ||
            pick.Segment < 0 || pick.Segment > curve.Shape.Segments)
            return;
        if (player.IsSneaking() && TrackPick.Read(held) != null)
            TargetItem.Clear(player, held);
        else
            item.Select(player, held, pick);
    }
}
