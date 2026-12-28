using Arc.Api.Client.Hints;
using Arc.Api.Client.Screen;
using Arc.Api.Util;
using ArcCreate.Screens.Stock;
using ArcCreate.Trains.Schedules;
using ArcCreate.Trains.Stations;
using ArcCreate.Wrenches;
using ConsolesForever.Core;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens.Trains;

internal static class TrainScreens
{
    private static ClientScreenType s_station;

    internal static int StationId => s_station.SceneId;

    internal static void Register()
    {
        s_station = ClientScreenType.Register(new Identifier(CreateMod.Id, "train_station"),
            (pad, data, layer) => new TrainStationScene(pad, layer, (BlockPos)data));
        StockScreens.Listen(StationPackets.Menu, (player, pos, buffer) =>
        {
            if (player.Level.GetBlockEntity(pos) is StationBlockEntity { Station: not null })
                s_station.Open(player.UserIndex, pos);
        });
        ButtonPromptCallback.Event.Register(Show);
    }

    private static void Show(ButtonPrompts prompts)
    {
        if (prompts.GetTargetBlock()?.GetBlock() is StationBlock && !prompts.GetPlayer().IsSneaking() &&
            prompts.GetHeldItem().GetItem() is not WrenchItem)
            prompts.SetUse(StringId.TooltipsOpen);
        if (prompts.GetTargetEntity() is { } entity &&
            Conductors.GetPrompt(prompts.GetPlayer(), entity) is { } prompt)
            prompts.SetUse(prompt);
    }
}
