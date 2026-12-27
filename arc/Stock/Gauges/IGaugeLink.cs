namespace ArcCreate.Stock.Gauges;

internal interface IGaugeLink
{
    GaugeLinks Gauges { get; }
    bool FeedsGauges { get; }
    bool PausesGauges { get; }
    bool IsRedstone { get; }

    void OnGaugesChanged();
}
