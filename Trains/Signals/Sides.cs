namespace ArcCreate.Trains.Signals;

internal sealed class Sides<T>
{
    private T _first;
    private T _second;

    internal Sides(T first, T second)
    {
        _first = first;
        _second = second;
    }

    internal T this[bool isFirst]
    {
        get => isFirst ? _first : _second;
        set
        {
            if (isFirst)
                _first = value;
            else
                _second = value;
        }
    }
}
