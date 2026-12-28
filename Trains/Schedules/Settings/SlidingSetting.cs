namespace ArcCreate.Trains.Schedules.Settings;

internal abstract class SlidingSetting : PartSetting
{
    protected SlidingSetting(string tagName, string titleKey) : base(tagName, titleKey)
    {
    }

    internal abstract float Share { get; }

    internal abstract string Print();

    internal abstract bool Move(int steps);

    internal abstract bool MoveTo(float share);
}
