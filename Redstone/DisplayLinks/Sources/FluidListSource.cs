using System;
using System.Collections.Generic;
using System.Globalization;
using Arc.Api.Transfer;
using ArcCreate.Decoration.Displays;
using ArcCreate.Redstone.Detectors;

namespace ArcCreate.Redstone.DisplayLinks.Sources;

internal sealed class FluidListSource : ListSource
{
    private const int UnitLetters = 2;
    private const long Bucket = 1000;

    internal FluidListSource() : base("list_fluids")
    {
    }

    protected override void Collect(DisplayContext context, List<ListEntry> entries)
    {
        if (context.SourceEntity is not SmartObserverBlockEntity observer || observer.FindFluids() is not { } fluids)
            return;
        var amounts = new Dictionary<FluidVariant, long>();
        fluids.Tally(observer.Filter, amounts);
        foreach (KeyValuePair<FluidVariant, long> amount in amounts)
            entries.Add(new ListEntry(amount.Value, Translate(amount.Key.Fluid.GetDescriptionId(0))));
    }

    protected override string[] Describe(DisplayContext context, ListEntry entry)
    {
        (string amount, string unit) = Describe(entry.Number, IsShortened(context));
        return new[] { amount, unit + " ", entry.Name + " " };
    }

    protected override BoardLayout Lay(DisplayContext context, DisplaySpace space, long highest)
    {
        int digits = Describe(highest, IsShortened(context)).Amount.Length;
        int numberRoom = Math.Min(space.GappedColumns, Math.Max(ShortestNumber, digits));
        return new BoardLayout("FluidList_" + digits,
            new BoardStyle(BoardStyle.Instant, numberRoom) { IsRightAligned = true },
            new BoardStyle(BoardStyle.Instant, UnitLetters) { IsWhole = true, HasGap = true },
            new BoardStyle(BoardStyle.Alphabet, Math.Max(space.GappedColumns - numberRoom - UnitLetters, 0)));
    }

    private static (string Amount, string Unit) Describe(long amount, bool isShortened)
    {
        return isShortened && amount >= Bucket
            ? (((double)amount / Bucket).ToString("0.0", CultureInfo.InvariantCulture),
                Translate("create.generic.unit.buckets"))
            : (Print(amount), Translate("create.generic.unit.millibuckets"));
    }
}
