namespace ArcCreate.Screens.Schedules;

internal readonly record struct PartPlace(int Step, int Wait, int Condition)
{
    private const int None = -1;

    internal PartPlace(int step) : this(step, None, None)
    {
    }

    internal bool IsStep => Condition == None;
}
