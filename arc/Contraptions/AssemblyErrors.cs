using System;
using System.Globalization;
using ConsolesForever.Util.Text;

namespace ArcCreate.Contraptions;

internal static class AssemblyErrors
{
    private const string FullKey = "create.";
    private const string Prefix = "create.gui.assembly.exception.";

    internal static string Describe(AssemblyException error)
    {
        bool isFull = error.Key.StartsWith(FullKey, StringComparison.Ordinal);
        string text = L10N.GetString(isFull ? error.Key : Prefix + error.Key)
            .Replace("_", "", StringComparison.Ordinal);
        for (int i = 0; i < error.Arguments.Length; i++)
            text = text.Replace("%" + (i + 1).ToString(CultureInfo.InvariantCulture) + "$s", error.Arguments[i],
                StringComparison.Ordinal);
        return text;
    }
}
