using ConsolesForever.Client.Players;
using ConsolesForever.Util.Text;

namespace ArcCreate.Rendering.Schematics;

internal abstract class SchematicTool
{
    private const string Prompt = "tooltip.arccreate.schematic_";

    protected SchematicTool(string name)
    {
        Name = name;
    }

    internal string Title => L10N.GetString("create.schematic.tool." + Name);
    internal string Description => L10N.GetString("arccreate.schematic.tool." + Name);
    internal string UsePrompt => Prompt + Name;
    internal string BackPrompt => HasBack ? UsePrompt + "_back" : null;
    internal virtual bool NeedsCreative => false;
    internal virtual bool NeedsPlacement => true;
    internal virtual bool HasBack => false;

    private string Name { get; }

    internal abstract void Use(BlueprintSession session, LocalPlayer player, bool isBack);
}
