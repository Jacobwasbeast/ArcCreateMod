using System.Text;
using ArcCreate.Belts;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Redstone.DisplayLinks.Sources;

internal sealed class ItemNamesSource : LineSource
{
    private const int LongestRow = 32;
    private const float Reach = 0.25f;

    internal ItemNamesSource() : base("combine_item_names")
    {
    }

    protected override string ReadLine(DisplayContext context, DisplaySpace space)
    {
        BlockPos pos = context.SourcePos;
        BlockPos step = pos - context.Link.Pos;
        var names = new StringBuilder();
        for (int i = 0; i < LongestRow && context.Level.HasChunkAt(pos) &&
                        context.Level.GetBlockEntity(pos) is IItemCarrier carrier; i++)
        {
            ItemInstance found = ItemInstance.Empty;
            carrier.HasCentred(Reach, item =>
            {
                found = item;
                return false;
            });
            if (!found.IsEmpty())
                names.Append(found.GetHoverName());
            pos += step;
        }

        return names.ToString();
    }
}
