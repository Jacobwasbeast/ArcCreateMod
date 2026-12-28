using System.Globalization;
using ArcCreate.Decoration.Clocks;

namespace ArcCreate.Redstone.DisplayLinks.Sources;

internal sealed class StopwatchSource : LineSource
{
    private const string StartTag = "StartTime";
    private const int TicksPerSecond = 20;
    private const int Sixty = 60;
    private const int HourLength = Sixty * Sixty;

    internal StopwatchSource() : base("stop_watch")
    {
    }

    internal override int RefreshTicks => TicksPerSecond;

    internal override void OnSignalReset(DisplayContext context)
    {
        context.Config.PutLong(StartTag, context.Level.GetGameTime());
    }

    protected override string ReadLine(DisplayContext context, DisplaySpace space)
    {
        if (context.SourceEntity is not CuckooClockBlockEntity clock || clock.Speed == 0.0f)
            return TimeSource.NoTime;
        if (!context.Config.Contains(StartTag))
            OnSignalReset(context);
        long seconds = (context.Level.GetGameTime() - context.Config.GetLong(StartTag)) / TicksPerSecond;
        long hours = seconds / HourLength;
        string minutes = Print(seconds / Sixty % Sixty);
        return (hours == 0 ? minutes.PadLeft(2) : Print(hours).PadLeft(2) + ":" + minutes.PadLeft(2, '0')) + ":" +
               Print(seconds % Sixty).PadLeft(2, '0');
    }

    protected override LineStyle GetStyle(DisplayContext context, string line) => LineStyle.Clock;

    private static string Print(long number) => number.ToString(CultureInfo.InvariantCulture);
}
