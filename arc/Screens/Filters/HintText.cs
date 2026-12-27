using System.Collections.Generic;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui;
using ConsolesForever.Packs;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens.Filters;

internal static class HintText
{
    private const int Width = 190;

    internal static List<HtmlString> Make(string name, string description)
    {
        var lines = new List<HtmlString>();
        AddLine(lines, name, MinecraftColour.HTMLColorWhite);
        Font font = Minecraft.GetInstance().Font;
        string line = "";
        foreach (string word in description.Split(' '))
        {
            string longer = line.Length == 0 ? word : line + " " + word;
            if (font.Width(longer) > Width)
            {
                AddLine(lines, line, MinecraftColour.HTMLColor7);
                longer = word;
            }

            line = longer;
        }

        if (line.Length > 0)
            AddLine(lines, line, MinecraftColour.HTMLColor7);
        return lines;
    }

    private static void AddLine(List<HtmlString> lines, string text, MinecraftColour colour)
    {
        lines.Add(new HtmlString("", colour, false, false, 0) { Text = text });
    }
}
