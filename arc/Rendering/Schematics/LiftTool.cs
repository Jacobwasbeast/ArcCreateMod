using ConsolesForever.Client.Players;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Schematics;

internal sealed class LiftTool : SchematicTool
{
    internal LiftTool() : base("move_y")
    {
    }

    internal override bool HasBack => true;

    internal override void Use(BlueprintSession session, LocalPlayer player, bool isBack)
    {
        session.Place(session.Placement.Move(Direction.UP, isBack ? -1 : 1));
    }
}
