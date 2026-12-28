using ConsolesForever.Core;

namespace ArcCreate.Redstone.Links;

internal interface ILinked
{
    FrequencyPair Frequencies { get; }

    BlockPos Location { get; }

    bool IsAlive { get; }

    bool IsListening { get; }

    int SentPower { get; }

    void Receive(int power);
}
