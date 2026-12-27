using System;
using System.Collections.Generic;

namespace ArcCreate.Redstone.DisplayLinks.Sources;

internal sealed class DeathsSource : ListSource
{
    internal DeathsSource() : base("player_deaths")
    {
    }

    protected override bool IsValueFirst => false;

    internal override IReadOnlyList<DisplayOption> GetOptions(DisplayContext context) => Array.Empty<DisplayOption>();

    protected override bool IsShortened(DisplayContext context) => false;

    protected override void Collect(DisplayContext context, List<ListEntry> entries) =>
        DeathTally.Of(context.Level).List(context.Level, entries);
}
