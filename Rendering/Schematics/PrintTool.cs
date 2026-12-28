using ConsolesForever.Client.Players;

namespace ArcCreate.Rendering.Schematics;

internal sealed class PrintTool : SchematicTool
{
    internal PrintTool() : base("print")
    {
    }

    internal override bool NeedsCreative => true;

    internal override void Use(BlueprintSession session, LocalPlayer player, bool isBack) => session.Print(player);
}
