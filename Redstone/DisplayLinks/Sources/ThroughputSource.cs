using System;
using ConsolesForever.Nbt;

namespace ArcCreate.Redstone.DisplayLinks.Sources;

internal sealed class ThroughputSource : LineSource, IItemCounter
{
    private const string IntervalName = "Interval";
    private const string RateTag = "Rate";
    private const string RatesTag = "PrevRates";
    private const string IndexTag = "Index";
    private const string TimeTag = "LastReceived";
    private const string AmountTag = "LastReceivedAmount";
    private const string InactiveTag = "Inactive";
    private const int RememberedRates = 10;
    private const int SlowRefreshTicks = 200;
    private const float NoRate = -1.0f;
    private const double TicksPerSecond = 20.0;
    private const double IntervalStep = 60.0;
    private const double Patience = 2.0;

    internal ThroughputSource() : base("item_throughput",
        new DisplayOption(IntervalName, KeyPrefix + "item_throughput.interval",
            KeyPrefix + "item_throughput.interval.second", KeyPrefix + "item_throughput.interval.minute",
            KeyPrefix + "item_throughput.interval.hour"))
    {
    }

    internal override int RefreshTicks => SlowRefreshTicks;

    public void OnItemsPassed(DisplayContext context, int count)
    {
        CompoundTag config = context.Config;
        long now = context.Level.GetGameTime();
        if (!config.Contains(TimeTag))
        {
            config.PutLong(TimeTag, now);
            return;
        }

        ListTag rates = config.GetList(RatesTag, Tag.TagFloat);
        if (rates.Size() != RememberedRates)
        {
            rates = new ListTag();
            for (int i = 0; i < RememberedRates; i++)
                rates.Add(new FloatTag(NoRate));
        }

        int index = config.GetInt(IndexTag) % RememberedRates;
        long elapsed = Math.Max(now - config.GetLong(TimeTag), 1);
        rates.Set(index, new FloatTag((float)count / elapsed));
        config.PutFloat(RateTag, GetMean(rates));
        config.Remove(InactiveTag);
        config.PutInt(AmountTag, count);
        config.PutLong(TimeTag, now);
        config.PutInt(IndexTag, index + 1);
        config.Put(RatesTag, rates);
    }

    protected override string ReadLine(DisplayContext context, DisplaySpace space)
    {
        CompoundTag config = context.Config;
        if (config.Contains(InactiveTag))
            return DisplayNumbers.Format(0.0);
        double rate = config.GetFloat(RateTag);
        long elapsed = context.Level.GetGameTime() - config.GetLong(TimeTag);
        if (rate > 0.0 && elapsed > config.GetInt(AmountTag) / rate * Patience)
            config.PutBoolean(InactiveTag, true);
        return DisplayNumbers.Format(rate * TicksPerSecond *
                                     Math.Pow(IntervalStep, config.GetInt(IntervalName)));
    }

    protected override LineStyle GetStyle(DisplayContext context, string line) => LineStyle.Number;

    private static float GetMean(ListTag rates)
    {
        float sum = 0.0f;
        int count = 0;
        for (int i = 0; i < RememberedRates; i++)
        {
            float rate = rates.GetFloat(i);
            if (rate < 0.0f)
                continue;
            sum += rate;
            count++;
        }

        return sum / count;
    }
}
