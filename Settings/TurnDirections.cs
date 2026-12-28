namespace ArcCreate.Settings;

internal static class TurnDirections
{
    internal const int Clockwise = 0;
    internal const int CounterClockwise = 1;

    internal static NumberSides Sides { get; } =
        new("create.generic.counter_clockwise", "create.generic.clockwise");

    internal static NumberRange Range { get; } = new("create.contraptions.windmill.rotation_direction",
        new NumberOption("create.generic.clockwise", 3, 1),
        new NumberOption("create.generic.counter_clockwise", 4, 5));
}
