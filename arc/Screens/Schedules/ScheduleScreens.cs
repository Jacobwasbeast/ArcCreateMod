using Arc.Api.Client.Screen;
using Arc.Api.Util;
using ArcCreate.Screens.Stock;
using ArcCreate.Trains.Schedules;

namespace ArcCreate.Screens.Schedules;

internal static class ScheduleScreens
{
    private static ClientScreenType s_schedule;
    private static ClientScreenType s_part;
    private static ClientScreenType s_item;

    internal static int ScheduleId => s_schedule.SceneId;
    internal static int PartId => s_part.SceneId;
    internal static int ItemId => s_item.SceneId;

    internal static void Register()
    {
        s_schedule = ClientScreenType.Register(new Identifier(CreateMod.Id, "schedule"),
            (pad, data, layer) => new ScheduleScene(pad, layer));
        s_part = ClientScreenType.Register(new Identifier(CreateMod.Id, "schedule_part"),
            (pad, data, layer) => new PartScene(pad, layer, (PartRequest)data));
        s_item = ClientScreenType.Register(new Identifier(CreateMod.Id, "schedule_item"),
            (pad, data, layer) => new ReferenceScene(pad, layer, (ItemRequest)data));
        StockScreens.Listen(SchedulePackets.Menu, (player, buffer) => s_schedule.Open(player.UserIndex));
    }

    internal static void Edit(int pad, PartRequest request) => s_part.Open(pad, request);

    internal static void PickItem(int pad, ItemRequest request) => s_item.Open(pad, request);
}
