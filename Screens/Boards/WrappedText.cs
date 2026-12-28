using System.Collections.Generic;
using ConsolesForever.Client;

namespace ArcCreate.Screens.Boards;

internal static class WrappedText
{
    internal static void Write(string text, int width, List<string> lines)
    {
        string line = "";
        foreach (string word in text.Split(' ', '\n'))
        {
            string longer = line.Length == 0 ? word : line + " " + word;
            if (line.Length > 0 && Minecraft.GetInstance().Font.Width(longer) > width)
            {
                lines.Add(line);
                longer = word;
            }

            line = longer;
        }

        lines.Add(line);
    }
}
