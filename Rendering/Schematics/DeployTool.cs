using ConsolesForever.Client.Players;

namespace ArcCreate.Rendering.Schematics;

internal sealed class DeployTool : SchematicTool
{
    internal DeployTool() : base("deploy")
    {
    }

    internal override bool NeedsPlacement => false;

    internal override void Use(BlueprintSession session, LocalPlayer player, bool isBack)
    {
        session.Place(session.Shown);
        session.Tool = SchematicTools.Push;
    }
}
