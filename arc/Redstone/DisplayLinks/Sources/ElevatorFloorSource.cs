using ArcCreate.Contraptions.Elevators;

namespace ArcCreate.Redstone.DisplayLinks.Sources;

internal sealed class ElevatorFloorSource : LineSource
{
    internal ElevatorFloorSource() : base("current_floor")
    {
    }

    protected override string ReadLine(DisplayContext context, DisplaySpace space)
    {
        return (context.SourceEntity as ElevatorContactBlockEntity)?.ShownFloor;
    }

    protected override bool AllowsLabel(DisplayContext context) => false;
}
