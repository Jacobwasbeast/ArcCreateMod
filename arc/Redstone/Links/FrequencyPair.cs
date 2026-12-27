namespace ArcCreate.Redstone.Links;

internal readonly record struct FrequencyPair(Frequency First, Frequency Second)
{
    internal Frequency Get(bool isFirst) => isFirst ? First : Second;

    internal FrequencyPair With(bool isFirst, Frequency frequency)
    {
        return isFirst ? this with { First = frequency } : this with { Second = frequency };
    }
}
