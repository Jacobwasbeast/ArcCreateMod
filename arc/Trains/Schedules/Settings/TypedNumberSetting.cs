namespace ArcCreate.Trains.Schedules.Settings;

internal sealed class TypedNumberSetting : NumberSetting
{
    internal TypedNumberSetting(string tagName, string titleKey, int most, int value)
        : base(tagName, titleKey, 0, most, value)
    {
        for (int left = most; left > 0; left /= 10)
            Digits++;
    }

    internal int Digits { get; }
}
