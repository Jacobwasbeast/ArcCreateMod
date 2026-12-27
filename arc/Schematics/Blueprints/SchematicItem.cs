using System.Collections.Generic;
using ArcCreate.Schematics.Files;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Packs;
using ConsolesForever.Util.Text;

namespace ArcCreate.Schematics.Blueprints;

public sealed class SchematicItem : Item
{
    public SchematicItem()
    {
        SetMaxStackSize(1);
    }

    public override void AppendHoverText(ItemInstance itemInstance, Player player, List<HtmlString> lines,
        bool advanced)
    {
        Blueprint? blueprint = Blueprint.Read(itemInstance);
        lines.Add(new HtmlString("",
            blueprint == null ? MinecraftColour.HTMLColorC : MinecraftColour.HTMLColor6, false, false, 0)
        {
            Text = blueprint is { } named
                ? SchematicNames.GetTitle(named.Key.File)
                : L10N.GetString("create.schematic.invalid")
        });
        base.AppendHoverText(itemInstance, player, lines, advanced);
    }
}
