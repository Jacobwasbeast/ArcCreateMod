using System.Collections.Generic;
using ArcCreate.Stock.Links;
using ConsolesForever.Items;
using ConsolesForever.Util.Text;

namespace ArcCreate.Stock.Requesters;

public sealed class RequesterItem : LinkedItem
{
    internal RequesterItem(RequesterBlock block) : base(block)
    {
    }

    protected override void Clear(ItemInstance stack)
    {
        base.Clear(stack);
        ProgrammedOrder.Clear(stack);
    }

    protected override void AppendContents(ItemInstance stack, List<HtmlString> lines)
    {
        ProgrammedOrder.AppendTo(lines, stack);
    }
}
