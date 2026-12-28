using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Settings;
using ConsolesForever.Core;
using ConsolesForever.Server.Players;

namespace ArcCreate.Logistics.Ejectors;

internal static class EjectorPackets
{
    private const double FarthestRider = 6.0;

    internal static Identifier Request { get; } = new(CreateMod.Id, "ejector_request");
    internal static Identifier Target { get; } = new(CreateMod.Id, "ejector_target");
    internal static Identifier Trigger { get; } = new(CreateMod.Id, "ejector_trigger");
    internal static Identifier Glide { get; } = new(CreateMod.Id, "ejector_glide");

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Target, (server, player, handler, buffer, sender) =>
            Aim(player, buffer.ReadBlockPos(), buffer.ReadVarInt(), buffer.ReadInt(), buffer.ReadByte()));
        ServerPlayNetworking.RegisterGlobalReceiver(Trigger, (server, player, handler, buffer, sender) =>
        {
            if (FindRidden(player, buffer.ReadBlockPos()) is { CanBeSteppedOn: true } ejector)
                ejector.Trigger();
        });
        ServerPlayNetworking.RegisterGlobalReceiver(Glide, (server, player, handler, buffer, sender) =>
        {
            if (FindRidden(player, buffer.ReadBlockPos()) != null && player.CanGlide())
                player.StartFallFlying();
        });
    }

    internal static void AskForTarget(ServerPlayer player, BlockPos ejector)
    {
        if (player.Connection != null)
            ServerPlayNetworking.Send(player, Request, PacketByteBufs.Create().WriteBlockPos(ejector));
    }

    internal static PacketByteBuf WriteTarget(BlockPos ejector, int distance, int rise, Direction facing)
    {
        return PacketByteBufs.Create().WriteBlockPos(ejector).WriteVarInt(distance).WriteInt(rise)
            .WriteByte(facing.Data2D);
    }

    private static void Aim(ServerPlayer player, BlockPos pos, int distance, int rise, int side)
    {
        if (SettingRights.MayChange(player, pos) && player.Level.GetBlockEntity(pos) is EjectorBlockEntity ejector)
            ejector.Aim(distance, rise, Direction.From2DDataValue(side));
    }

    private static EjectorBlockEntity FindRidden(ServerPlayer player, BlockPos pos)
    {
        return pos.DistSqr(player.X, player.Y, player.Z) <= FarthestRider * FarthestRider &&
               player.Level.HasChunkAt(pos) && !player.IsSpectator()
            ? player.Level.GetBlockEntity(pos) as EjectorBlockEntity
            : null;
    }
}
