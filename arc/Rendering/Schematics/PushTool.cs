using ConsolesForever.Client.Players;

namespace ArcCreate.Rendering.Schematics;

internal sealed class PushTool : SchematicTool
{
    internal PushTool() : base("move")
    {
    }

    internal override bool HasBack => true;

    internal override void Use(BlueprintSession session, LocalPlayer player, bool isBack)
    {
        session.Place(session.Placement.Move(player.GetDirection(), isBack ? -1 : 1));
    }
}
