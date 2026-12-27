using System;
using System.Collections.Generic;
using ArcCreate.Decoration.Displays;

namespace ArcCreate.Redstone.DisplayLinks.Sources;

internal abstract class LineSource : DisplaySource
{
    private const string LabelName = "Label";

    private static readonly DisplayOption s_label = new(LabelName, KeyPrefix + "label");

    private readonly DisplayOption[] _options;

    protected LineSource(string name, params DisplayOption[] options) : base(name)
    {
        _options = new DisplayOption[options.Length + 1];
        _options[0] = s_label;
        options.CopyTo(_options, 1);
    }

    internal override bool IsSingleLine => true;

    internal override IReadOnlyList<DisplayOption> GetOptions(DisplayContext context)
    {
        return AllowsLabel(context) ? _options : new ArraySegment<DisplayOption>(_options, 1, _options.Length - 1);
    }

    internal override IReadOnlyList<DisplayRow> Read(DisplayContext context, DisplaySpace space)
    {
        string line = ReadLine(context, space);
        LineStyle style = GetStyle(context, line);
        string label = GetLabel(context);
        if (label.Length == 0 || line == null && !space.IsBoard)
            return new[] { new DisplayRow(new BoardLayout(style.Key, Lay(style, space.Columns)), line ?? "") };
        int labelRoom = label.Length + 1;
        var labelStyle = new BoardStyle(BoardStyle.Alphabet, Math.Min(space.Columns, labelRoom));
        BoardStyle[] styles = labelRoom < space.Columns
            ? new[] { labelStyle, Lay(style, space.Columns - labelRoom) }
            : new[] { labelStyle };
        var layout = new BoardLayout(label.Length + "_Labeled_" + style.Key, styles);
        return new[] { new DisplayRow(layout, label + " ", line ?? "") };
    }

    protected abstract string ReadLine(DisplayContext context, DisplaySpace space);

    protected virtual LineStyle GetStyle(DisplayContext context, string line) => LineStyle.Text;

    protected virtual bool AllowsLabel(DisplayContext context) => true;

    protected string GetLabel(DisplayContext context)
    {
        return AllowsLabel(context) ? context.Config.GetString(LabelName) : "";
    }

    private static BoardStyle Lay(LineStyle style, int letters)
    {
        return new BoardStyle(style.Cycle, letters) { IsWide = style.IsWide };
    }
}
