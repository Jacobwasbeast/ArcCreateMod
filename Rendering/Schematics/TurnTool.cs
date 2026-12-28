using ConsolesForever.Client.Players;

namespace ArcCreate.Rendering.Schematics;

internal sealed class TurnTool : SchematicTool
{
    private const int BackQuarters = 3;

    internal TurnTool() : base("rotate")
    {
    }

    internal override bool HasBack => true;

    internal override void Use(BlueprintSession session, LocalPlayer player, bool isBack)
    {
        session.Place(session.Placement.Turn(session.Size, isBack ? BackQuarters : 1));
    }
}
