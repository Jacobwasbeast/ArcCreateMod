using System.Globalization;
using ConsolesForever.Client;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens;

internal static class PadMessages
{
    internal static void Show(int pad, string key, params string[] values)
    {
        string text = L10N.GetString(key);
        for (int i = 0; i < values.Length; i++)
            text = text.Replace("%" + (i + 1).ToString(CultureInfo.InvariantCulture) + "$s", values[i]);
        Minecraft.GetInstance().Gui.AddMessage(text, pad, false, false, false, true);
    }
}
