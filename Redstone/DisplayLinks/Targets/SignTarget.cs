using System.Collections.Generic;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Redstone.DisplayLinks.Targets;

internal sealed class SignTarget : DisplayTarget
{
    private const int Lines = 4;
    private const int Letters = 15;
    private const float BarShare = 6.0f / 9.0f;

    internal override DisplaySpace Measure(Level level, BlockPos pos)
    {
        return new DisplaySpace(Lines, Letters) { BarShare = BarShare };
    }

    internal override void Write(DisplayContext context, int line, IReadOnlyList<DisplayRow> rows)
    {
        if (context.TargetEntity is not SignBlockEntity sign)
            return;
        bool isChanged = false;
        for (int i = 0; i < rows.Count && i + line < Lines; i++)
        {
            if (i == 0)
                DisplayReservations.Reserve(sign, line, context.Link.Pos);
            else if (DisplayReservations.IsReserved(sign, i + line, context.Link.Pos))
                break;
            string text = rows[i].Text;
            if (text.Length > Letters)
                text = text.Substring(0, Letters);
            if (sign.Messages[i + line] == text)
                continue;
            sign.SetMessage(i + line, ref text);
            isChanged = true;
        }

        if (isChanged)
            TargetUpdates.Send(sign);
    }
}
