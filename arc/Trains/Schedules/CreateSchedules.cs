using Arc.Api.Event.Player;
using ArcCreate.Contraptions.Interactions;
using ConsolesForever.Items;

namespace ArcCreate.Trains.Schedules;

internal static class CreateSchedules
{
    internal static ScheduleItem Item { get; private set; }

    internal static void Register()
    {
        ScheduleParts.Register();
        Item = new ScheduleItem();
        CreateRegistry.AddItem("schedule", Item);
        SchedulePackets.Register();
        UseEntityCallback.Event.Register(Conductors.Use);
        MovedInteraction.Register(CreateMod.BurnerBlock, new BurnerConductorInteraction());
    }
}
