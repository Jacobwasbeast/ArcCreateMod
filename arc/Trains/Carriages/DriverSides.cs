namespace ArcCreate.Trains.Carriages;

internal readonly record struct DriverSides(bool IsFront, bool IsBack)
{
    internal bool IsAny => IsFront || IsBack;

    public static DriverSides operator |(DriverSides first, DriverSides second)
    {
        return new DriverSides(first.IsFront || second.IsFront, first.IsBack || second.IsBack);
    }
}
