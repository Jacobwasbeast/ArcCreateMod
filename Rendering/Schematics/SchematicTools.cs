namespace ArcCreate.Rendering.Schematics;

internal static class SchematicTools
{
    internal static SchematicTool Deploy { get; } = new DeployTool();
    internal static SchematicTool Push { get; } = new PushTool();

    internal static SchematicTool[] All { get; } =
        { Deploy, Push, new LiftTool(), new TurnTool(), new FlipTool(), new PrintTool() };
}
