using System;
using System.Collections.Generic;
using System.Globalization;
using ArcCreate.Decoration.Displays;

namespace ArcCreate.Redstone.DisplayLinks.Sources;

internal abstract class ListSource : DisplaySource
{
    protected const int ShortestNumber = 3;
    private const string FormatName = "Format";
    private const int LeastDigits = 4;
    private const int Thousand = 1000;
    private const int Million = 1000000;

    private static readonly DisplayOption[] s_options =
    {
        new(FormatName, KeyPrefix + "value_list.display", KeyPrefix + "value_list.shortened",
            KeyPrefix + "value_list.full_number")
    };

    protected ListSource(string name) : base(name)
    {
    }

    protected virtual bool IsValueFirst => true;
    protected virtual bool IsSorted => true;

    internal override IReadOnlyList<DisplayOption> GetOptions(DisplayContext context) => s_options;

    internal override IReadOnlyList<DisplayRow> Read(DisplayContext context, DisplaySpace space)
    {
        var entries = new List<ListEntry>();
        Collect(context, entries);
        if (IsSorted)
            entries.Sort(Compare);
        int count = Math.Min(entries.Count, space.Rows * space.EntriesPerRow);
        var rows = new List<DisplayRow>(count);
        if (count == 0)
            return rows;
        BoardLayout layout = Lay(context, space, FindHighest(entries));
        for (int i = 0; i < count; i++)
            rows.Add(new DisplayRow(layout, Describe(context, entries[i])));
        return rows;
    }

    protected abstract void Collect(DisplayContext context, List<ListEntry> entries);

    protected virtual bool IsShortened(DisplayContext context) => context.Config.GetInt(FormatName) == 0;

    protected virtual string[] Describe(DisplayContext context, ListEntry entry)
    {
        string name = entry.Name + " ";
        if (!IsShortened(context))
        {
            string number = Print(entry.Number) + " ";
            return IsValueFirst ? new[] { number, name } : new[] { name, number };
        }

        string value = Print(entry.Number);
        string unit = " ";
        if (entry.Number >= Million)
        {
            value = Print(entry.Number / Million);
            unit = Translate(KeyPrefix + "value_list.million") + " ";
        }
        else if (entry.Number >= Thousand)
        {
            value = Print(entry.Number / Thousand);
            unit = Translate(KeyPrefix + "value_list.thousand") + " ";
        }

        return IsValueFirst ? new[] { value, unit, name } : new[] { name, value, unit };
    }

    protected virtual BoardLayout Lay(DisplayContext context, DisplaySpace space, long highest)
    {
        bool isShortened = IsShortened(context);
        int digits = isShortened ? 0 : Math.Max(LeastDigits, Print(highest).Length);
        int numberRoom = Math.Min(space.GappedColumns, Math.Max(ShortestNumber, digits));
        int nameRoom = Math.Max(space.GappedColumns - numberRoom - (isShortened ? 1 : 0), 0);
        var name = new BoardStyle(BoardStyle.Alphabet, nameRoom) { HasGap = !IsValueFirst };
        var value = new BoardStyle(BoardStyle.Instant, numberRoom)
        {
            HasGap = !isShortened && IsValueFirst, IsRightAligned = true
        };
        string key = "ValueList_" + (IsValueFirst ? "first_" : "last_") + digits;
        if (!isShortened)
            return IsValueFirst ? new BoardLayout(key, value, name) : new BoardLayout(key, name, value);
        var unit = new BoardStyle(BoardStyle.Instant, 1) { HasGap = IsValueFirst };
        return IsValueFirst ? new BoardLayout(key, value, unit, name) : new BoardLayout(key, name, value, unit);
    }

    protected static string Print(long number) => number.ToString(CultureInfo.InvariantCulture);

    private static long FindHighest(List<ListEntry> entries)
    {
        long highest = 0L;
        foreach (ListEntry entry in entries)
            highest = Math.Max(highest, entry.Number);
        return highest;
    }

    private static int Compare(ListEntry first, ListEntry second)
    {
        int order = second.Number.CompareTo(first.Number);
        return order != 0 ? order : string.CompareOrdinal(first.Name, second.Name);
    }
}
