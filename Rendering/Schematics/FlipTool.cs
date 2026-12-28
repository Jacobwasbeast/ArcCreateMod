using ConsolesForever.Client.Players;

namespace ArcCreate.Rendering.Schematics;

internal sealed class FlipTool : SchematicTool
{
    internal FlipTool() : base("flip")
    {
    }

    internal override void Use(BlueprintSession session, LocalPlayer player, bool isBack)
    {
        session.Place(session.Placement.Flip(session.Size, player.GetDirection().Axis));
    }
}
