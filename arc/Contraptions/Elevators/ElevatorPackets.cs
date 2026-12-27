using System;
using System.Collections.Generic;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Decoration.Doors;
using ArcCreate.Settings;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Server.Players;
using ConsolesForever.Sounds;

namespace ArcCreate.Contraptions.Elevators;

internal static class ElevatorPackets
{
    private const double CallReach = 50.0;
    private const float ClickVolume = 0.35f;
    private const float ClickPitch = 1.5f;
    private const float SoundRange = 16.0f;

    internal static event Action<Player, BlockPos> Opening;

    internal static Identifier Floors { get; } = new(CreateMod.Id, "elevator_floors");
    internal static Identifier Target { get; } = new(CreateMod.Id, "elevator_target");
    internal static Identifier Contact { get; } = new(CreateMod.Id, "elevator_contact");

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Target, (server, player, handler, buf, sender) =>
            Call(player, buf.ReadVarInt(), buf.ReadVarInt()));
        ServerPlayNetworking.RegisterGlobalReceiver(Contact, (server, player, handler, buf, sender) =>
            Change(player, buf.ReadBlockPos(), buf.ReadString(), buf.ReadString(), buf.ReadByte()));
    }

    internal static void Open(Player player, BlockPos pos) => Opening?.Invoke(player, pos);

    internal static PacketByteBuf WriteTarget(ContraptionEntity entity, int y)
    {
        return PacketByteBufs.Create().WriteVarInt(entity.Id).WriteVarInt(y);
    }

    internal static PacketByteBuf WriteContact(BlockPos pos, string shortName, string longName, DoorControl doors)
    {
        PacketByteBuf buf = PacketByteBufs.Create().WriteBlockPos(pos);
        buf.WriteString(shortName);
        buf.WriteString(longName);
        buf.WriteByte((byte)doors);
        return buf;
    }

    internal static void SendFloors(ContraptionEntity entity, ElevatorContraption cabin)
    {
        PacketByteBuf buf = PacketByteBufs.Create();
        buf.WriteVarInt(entity.Id);
        buf.WriteVarInt(cabin.Floors.Count);
        foreach (Floor floor in cabin.Floors)
            floor.Write(buf);
        foreach (ServerPlayer player in PlayerLookup.Tracking(entity))
            ServerPlayNetworking.Send(player, Floors, buf);
    }

    internal static List<Floor> ReadFloors(PacketByteBuf buf)
    {
        int count = buf.ReadVarInt();
        var floors = new List<Floor>();
        for (int i = 0; i < count; i++)
            floors.Add(Floor.Read(buf));
        return floors;
    }

    private static void Call(ServerPlayer player, int id, int y)
    {
        if (!player.IsAlive() || player.IsSpectator() ||
            player.Level.GetEntity(id) is not ContraptionEntity { Contraption: ElevatorContraption cabin } entity ||
            player.DistanceToSqr(entity.X, entity.Y, entity.Z) > CallReach * CallReach || !cabin.Reaches(y) ||
            ElevatorColumns.Find(player.Level, cabin.Column) is not { } column || column.FindContact(y) == null)
            return;
        CreateElevators.Contact.Call(column, player.Level, column.Coords.At(y));
        BlockPos pos = player.GetCommandSenderBlockPosition();
        player.Level.PlaySound(null, pos, SoundEvents.ItemframeAddItem, SoundSource.Blocks, ClickVolume, ClickPitch,
            SoundRange);
        ContraptionSounds.PlayAssembled(player.Level, pos);
    }

    private static void Change(Player player, BlockPos pos, string shortName, string longName, int doors)
    {
        if (!SettingRights.MayChange(player, pos) || shortName.Length > Floor.LongestShortName ||
            longName.Length > Floor.LongestLongName ||
            player.Level.GetBlockEntity(pos) is not ElevatorContactBlockEntity contact)
            return;
        contact.Rename(shortName, longName);
        contact.SetDoors(DoorControls.FromIndex(doors));
    }
}
