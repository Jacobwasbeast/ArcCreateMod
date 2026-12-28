using System;

namespace ArcCreate.Redstone.DisplayLinks.Sources;

internal abstract class ShareSource : LineSource
{
    protected const string ModeName = "Mode";
    private const int LongestBar = 128;
    private const int Percent = 100;
    private const char Filled = '\u2588';
    private const char Empty = '\u2592';

    protected ShareSource(string name, params DisplayOption[] options) : base(name, options)
    {
    }

    protected override string ReadLine(DisplayContext context, DisplaySpace space)
    {
        if (ReadShare(context) is not { } share)
            return null;
        if (!ShowsBar(context))
            return Describe(context, space, share);
        string label = GetLabel(context);
        int room = space.Columns - (label.Length == 0 ? 0 : label.Length + 1);
        int length = (int)(Math.Min(room, LongestBar) * space.BarShare);
        if (length < 1)
            return null;
        int filled = (int)(Math.Clamp(share, 0.0f, 1.0f) * length);
        return new string(Filled, filled) + new string(Empty, length - filled);
    }

    protected override LineStyle GetStyle(DisplayContext context, string line)
    {
        return ShowsBar(context) ? LineStyle.Bar : LineStyle.Number;
    }

    protected virtual string Describe(DisplayContext context, DisplaySpace space, float share)
    {
        return Math.Clamp((int)(share * Percent), 0, Percent) + "%";
    }

    protected abstract float? ReadShare(DisplayContext context);

    protected abstract bool ShowsBar(DisplayContext context);
}
