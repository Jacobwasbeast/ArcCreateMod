using Arc.Api.Networking;
using Arc.Api.Util;
using ConsolesForever.Core;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Players;

namespace ArcCreate.Arms;

internal static class ArmPackets
{
    private const string PointsTag = "Points";
    private const double FarthestPlayer = 12.0;

    internal static Identifier Request { get; } = new(CreateMod.Id, "arm_request");
    internal static Identifier Order { get; } = new(CreateMod.Id, "arm_order");
    internal static Identifier Points { get; } = new(CreateMod.Id, "arm_points");

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Points,
            (server, player, handler, buffer, sender) => Receive(player, buffer.ReadBlockPos(), buffer.ReadNbt()));
    }

    internal static void AskForPoints(ServerPlayer player, BlockPos arm)
    {
        if (player.Connection != null)
            ServerPlayNetworking.Send(player, Request, PacketByteBufs.Create().WriteBlockPos(arm));
    }

    internal static void ShowOrder(ServerPlayer player, ArmOrder order)
    {
        if (player.Connection != null)
            ServerPlayNetworking.Send(player, Order, PacketByteBufs.Create().WriteVarInt(order.Id));
    }

    internal static PacketByteBuf Write(BlockPos arm, ListTag points)
    {
        var tag = new CompoundTag();
        tag.Put(PointsTag, points);
        return PacketByteBufs.Create().WriteBlockPos(arm).WriteNbt(tag);
    }

    private static void Receive(ServerPlayer player, BlockPos pos, CompoundTag tag)
    {
        if (tag == null || player.IsSpectator() ||
            player.DistanceToSqr(pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5) > FarthestPlayer * FarthestPlayer ||
            !player.Level.HasChunkAt(pos) || player.Level.GetBlockEntity(pos) is not ArmBlockEntity arm ||
            arm.Points.IsAssigned)
            return;
        ListTag points = tag.GetList(PointsTag, Tag.TagCompound);
        if (points.Size() <= ArmPoints.MostPoints)
            arm.Assign(points);
    }
}
