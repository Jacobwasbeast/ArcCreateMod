using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Decoration.Doors;
using ArcCreate.Settings;
using ArcCreate.Trains.Running;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Server.Players;

namespace ArcCreate.Trains.Stations;

internal static class StationPackets
{
    internal const int LongestName = 25;
    internal const int LongestTrainName = 35;

    internal static Identifier Menu { get; } = new(CreateMod.Id, "station_menu");
    private static Identifier Rename { get; } = new(CreateMod.Id, "station_rename");
    private static Identifier Doors { get; } = new(CreateMod.Id, "station_doors");
    private static Identifier Act { get; } = new(CreateMod.Id, "station_act");
    private static Identifier Train { get; } = new(CreateMod.Id, "station_train");

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Rename, (server, player, handler, buffer, sender) =>
        {
            if (Find(player, buffer.ReadBlockPos()) is { } station)
                station.Rename(buffer.ReadString(LongestName));
        });
        ServerPlayNetworking.RegisterGlobalReceiver(Doors, (server, player, handler, buffer, sender) =>
        {
            if (Find(player, buffer.ReadBlockPos()) is { } station)
                station.SetDoors(DoorControls.FromIndex(buffer.ReadUnsignedByte()));
        });
        ServerPlayNetworking.RegisterGlobalReceiver(Act, (server, player, handler, buffer, sender) =>
        {
            if (Find(player, buffer.ReadBlockPos()) is { } station)
                Perform(station, (StationAction)buffer.ReadUnsignedByte(), player);
        });
        ServerPlayNetworking.RegisterGlobalReceiver(Train, (server, player, handler, buffer, sender) =>
        {
            if (Find(player, buffer.ReadBlockPos())?.Station?.ImminentTrain is { } train)
                train.Describe(buffer.ReadString(LongestTrainName), buffer.ReadUnsignedByte());
        });
    }

    internal static void Open(Player player, BlockPos pos)
    {
        if (player is ServerPlayer { Connection: not null } receiver)
            ServerPlayNetworking.Send(receiver, Menu, PacketByteBufs.Create().WriteBlockPos(pos));
    }

    internal static (Identifier, PacketByteBuf) WriteName(BlockPos pos, string name)
    {
        return (Rename, PacketByteBufs.Create().WriteBlockPos(pos).WriteString(name));
    }

    internal static (Identifier, PacketByteBuf) WriteDoors(BlockPos pos, DoorControl doors)
    {
        return (Doors, PacketByteBufs.Create().WriteBlockPos(pos).WriteByte((int)doors));
    }

    internal static (Identifier, PacketByteBuf) WriteAction(BlockPos pos, StationAction action)
    {
        return (Act, PacketByteBufs.Create().WriteBlockPos(pos).WriteByte((int)action));
    }

    internal static (Identifier, PacketByteBuf) WriteTrain(BlockPos pos, string name, int look)
    {
        return (Train, PacketByteBufs.Create().WriteBlockPos(pos).WriteString(name).WriteByte(look));
    }

    private static StationBlockEntity Find(Player player, BlockPos pos)
    {
        return SettingRights.MayChange(player, pos) ? player.Level.GetBlockEntity(pos) as StationBlockEntity : null;
    }

    private static void Perform(StationBlockEntity station, StationAction action, Player player)
    {
        switch (action)
        {
            case StationAction.StartAssembling:
                station.StartAssembling(player);
                break;
            case StationAction.StopAssembling:
                station.StopAssembling();
                break;
            case StationAction.Assemble when station.IsAssembling:
                station.Assemble(player);
                break;
            case StationAction.TakeSchedule when station.Station?.PresentTrain is { } train:
                station.ReturnSchedule(train, player);
                break;
        }
    }
}
