using ArcCreate.Trains.Schedules.Conditions;
using ArcCreate.Trains.Schedules.Instructions;

namespace ArcCreate.Trains.Schedules;

internal static class ScheduleParts
{
    internal static PartCatalog Instructions { get; } = new("create.schedule.instruction.");
    internal static PartCatalog Conditions { get; } = new("create.schedule.condition.");

    internal static void Register()
    {
        Instructions.Add(() => new TravelInstruction());
        Instructions.Add(() => new DeliveryInstruction());
        Instructions.Add(() => new RetrievalInstruction());
        Instructions.Add(() => new TitleInstruction());
        Instructions.Add(() => new ThrottleInstruction());
        Conditions.Add(() => new DelayCondition());
        Conditions.Add(() => new ClockCondition());
        Conditions.Add(() => new FluidCargoCondition());
        Conditions.Add(() => new ItemCargoCondition());
        Conditions.Add(() => new LinkCondition());
        Conditions.Add(() => new PassengerCondition());
        Conditions.Add(() => new IdleCondition());
        Conditions.Add(() => new UnloadedCondition());
        Conditions.Add(() => new PoweredCondition());
    }
}
