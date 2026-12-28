using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Notices;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Players;

namespace ArcCreate.Trains.Schedules;

internal static class SchedulePackets
{
    private const int LargestSchedule = 24000;
    private const string TooLargeKey = "arccreate.schedule.too_large";

    internal static Identifier Menu { get; } = new(CreateMod.Id, "schedule_menu");
    private static Identifier Edit { get; } = new(CreateMod.Id, "schedule_edit");

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Edit, (server, player, handler, buffer, sender) =>
        {
            CompoundTag tag = buffer.ReadableBytes() <= LargestSchedule ? buffer.ReadNbt() : null;
            ItemInstance held = player.GetMainHandItem();
            if (tag != null && held.GetItem() is ScheduleItem)
                ScheduleItem.Write(held, Schedule.Load(tag));
            else if (tag == null)
                PlayerNotice.Tell(player, TooLargeKey);
        });
    }

    internal static void Open(Player player)
    {
        if (player is ServerPlayer { Connection: not null } receiver)
            ServerPlayNetworking.Send(receiver, Menu, PacketByteBufs.Create());
    }

    internal static (Identifier, PacketByteBuf) Write(Schedule schedule)
    {
        return (Edit, PacketByteBufs.Create().WriteNbt(schedule.Save()));
    }
}
