using System.Globalization;
using ArcCreate.Decoration.Displays;

namespace ArcCreate.Redstone.DisplayLinks.Sources;

internal sealed class NixieTubeSource : LineSource
{
    internal NixieTubeSource() : base("nixie_tube")
    {
    }

    protected override string ReadLine(DisplayContext context, DisplaySpace space)
    {
        return (context.SourceEntity as NixieTubeBlockEntity)?.FullText;
    }

    protected override bool AllowsLabel(DisplayContext context) => context.TargetEntity is not NixieTubeBlockEntity;

    protected override LineStyle GetStyle(DisplayContext context, string line)
    {
        return int.TryParse(line, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out _)
            ? LineStyle.Number
            : LineStyle.Text;
    }
}
