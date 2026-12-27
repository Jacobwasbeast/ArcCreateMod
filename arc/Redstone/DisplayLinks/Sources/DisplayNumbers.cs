using System.Globalization;

namespace ArcCreate.Redstone.DisplayLinks.Sources;

internal static class DisplayNumbers
{
    internal static string Format(double number) => number.ToString("#,##0.##", CultureInfo.InvariantCulture);
}
