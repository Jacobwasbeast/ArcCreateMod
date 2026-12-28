using System;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Players;

namespace ArcCreate.Contraptions.Networking;

internal static class ContraptionPackets
{
    private const int PartSize = 30000;
    private const double FastestMotion = 10.0;

    internal static Identifier Data { get; } = new(CreateMod.Id, "contraption_data");
    internal static Identifier Stall { get; } = new(CreateMod.Id, "contraption_stall");
    internal static Identifier Block { get; } = new(CreateMod.Id, "contraption_block");
    internal static Identifier BlockData { get; } = new(CreateMod.Id, "contraption_block_data");
    internal static Identifier Seats { get; } = new(CreateMod.Id, "contraption_seats");
    internal static Identifier Switches { get; } = new(CreateMod.Id, "contraption_switches");
    internal static Identifier Disassembly { get; } = new(CreateMod.Id, "contraption_disassembly");
    internal static Identifier Gantry { get; } = new(CreateMod.Id, "gantry_contraption");
    internal static Identifier Motion { get; } = new(CreateMod.Id, "client_motion");

    internal static void Register()
    {
        EntityTrackingEvents.StartTracking.Register(SendData);
        ServerPlayNetworking.RegisterGlobalReceiver(Motion, (server, player, handler, buf, sender) =>
        {
            var motion = new Vector3d(buf.ReadDouble(), buf.ReadDouble(), buf.ReadDouble());
            MovePlayer(player, motion, buf.ReadFloat());
        });
    }

    private static void MovePlayer(ServerPlayer player, Vector3d motion, float limbSwing)
    {
        if (!(motion.LengthSquared < FastestMotion * FastestMotion))
            return;
        player.Xd = motion.X;
        player.Yd = motion.Y;
        player.Zd = motion.Z;
        player.OnGround = true;
        player.FallDistance = 0.0f;
        player.Connection.AboveGroundTickCount = 0;
        player.AnimationSpeed = Math.Clamp(limbSwing, 0.0f, 1.0f);
    }

    private static void SendData(Entity entity, ServerPlayer player)
    {
        if (entity is not ContraptionEntity { Contraption: not null } contraption)
            return;
        var tag = new CompoundTag();
        contraption.SaveMoved(tag, true);
        byte[] bytes = PacketByteBufs.Create().WriteNbt(tag).GetWrittenBytes();
        int parts = (bytes.Length + PartSize - 1) / PartSize;
        for (int part = 0; part < parts; part++)
        {
            int start = part * PartSize;
            PacketByteBuf buf = PacketByteBufs.Create();
            buf.WriteVarInt(entity.Id);
            buf.WriteVarInt(part);
            buf.WriteVarInt(parts);
            buf.WriteBytes(bytes, start, Math.Min(PartSize, bytes.Length - start));
            ServerPlayNetworking.Send(player, Data, buf);
        }
    }

    internal static void SendStall(ContraptionEntity entity)
    {
        PacketByteBuf buf = PacketByteBufs.Create();
        buf.WriteVarInt(entity.Id);
        buf.WriteBoolean(entity.IsStalled);
        buf.WriteDouble(entity.X);
        buf.WriteDouble(entity.Y);
        buf.WriteDouble(entity.Z);
        buf.WriteFloat(entity.StalledAngle);
        SendToTracking(entity, Stall, buf);
    }

    internal static void SendBlock(ContraptionEntity entity, BlockPos local, BlockState state)
    {
        PacketByteBuf buf = PacketByteBufs.Create();
        buf.WriteVarInt(entity.Id);
        buf.WriteBlockPos(local);
        buf.WriteVarInt(ConsolesForever.Blocks.Block.GetStateId(state));
        SendToTracking(entity, Block, buf);
    }

    internal static void SendBlockData(ContraptionEntity entity, MovedBlock block)
    {
        PacketByteBuf buf = PacketByteBufs.Create();
        buf.WriteVarInt(entity.Id);
        buf.WriteBlockPos(block.Pos);
        buf.WriteNbt(block.ClientData);
        SendToTracking(entity, BlockData, buf);
    }

    internal static void SendSeats(ContraptionEntity entity)
    {
        PacketByteBuf buf = PacketByteBufs.Create();
        buf.WriteVarInt(entity.Id);
        entity.Contraption.Seats.Write(buf);
        SendToTracking(entity, Seats, buf);
    }

    internal static void SendSwitches(ContraptionEntity entity)
    {
        PacketByteBuf buf = PacketByteBufs.Create();
        buf.WriteVarInt(entity.Id);
        entity.Contraption.Switches.Write(buf);
        SendToTracking(entity, Switches, buf);
    }

    internal static void SendDisassembly(ContraptionEntity entity, StructureTransform transform)
    {
        PacketByteBuf buf = PacketByteBufs.Create();
        buf.WriteVarInt(entity.Id);
        transform.Write(buf);
        SendToTracking(entity, Disassembly, buf);
    }

    internal static void SendGantry(ContraptionEntity entity, double coordinate, float speed, float limit)
    {
        PacketByteBuf buf = PacketByteBufs.Create();
        buf.WriteVarInt(entity.Id);
        buf.WriteDouble(coordinate);
        buf.WriteFloat(speed);
        buf.WriteFloat(limit);
        SendToTracking(entity, Gantry, buf);
    }

    private static void SendToTracking(ContraptionEntity entity, Identifier channel, PacketByteBuf buf)
    {
        if (entity.Level.IsClientSide)
            return;
        foreach (ServerPlayer player in PlayerLookup.Tracking(entity))
            ServerPlayNetworking.Send(player, channel, buf);
    }
}
