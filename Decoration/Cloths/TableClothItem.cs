using System.Collections.Generic;
using ArcCreate.Stock.Requesters;
using ConsolesForever.Blocks;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Packs;
using ConsolesForever.Util.Text;

namespace ArcCreate.Decoration.Cloths;

public sealed class TableClothItem : BlockItem
{
    public TableClothItem(Block block) : base(block)
    {
    }

    public override bool IsFoil(ItemInstance itemInstance) => ProgrammedOrder.Read(itemInstance) != null;

    public override void AppendHoverText(ItemInstance itemInstance, Player player, List<HtmlString> lines,
        bool advanced)
    {
        base.AppendHoverText(itemInstance, player, lines, advanced);
        if (!IsFoil(itemInstance))
            return;
        lines.Add(new HtmlString(L10N.GetString("create.table_cloth.shop_configured"), MinecraftColour.HTMLColor6,
            false, false, 0));
        ProgrammedOrder.AppendTo(lines, itemInstance);
    }
}
