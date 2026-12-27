namespace ArcCreate.Redstone.Detectors;

internal interface IMeasured
{
    int LowestAmount { get; }

    int HighestAmount { get; }

    int Amount { get; }

    string AmountKey { get; }
}
