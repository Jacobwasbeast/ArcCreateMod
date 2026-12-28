using ArcCreate.Redstone.Links;
using ConsolesForever.Blocks;
using ConsolesForever.Core;

namespace ArcCreate.Redstone.Controllers;

internal sealed class ControllerSignal : ILinked
{
    private const int Timeout = 30;

    private int _remaining = Timeout;

    internal ControllerSignal(BlockPos location, FrequencyPair frequencies)
    {
        Location = location;
        Frequencies = frequencies;
    }

    public FrequencyPair Frequencies { get; }

    public BlockPos Location { get; private set; }

    public bool IsAlive => _remaining > 0;

    public bool IsListening => false;

    public int SentPower => IsAlive ? Block.SignalMax : 0;

    public void Receive(int power)
    {
    }

    internal void Hold(BlockPos location)
    {
        Location = location;
        _remaining = Timeout;
    }

    internal void Release() => _remaining = 0;

    internal void Tick() => _remaining--;
}
