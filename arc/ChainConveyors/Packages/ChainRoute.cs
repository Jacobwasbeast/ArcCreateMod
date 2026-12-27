using ArcCreate.Packages;
using ConsolesForever.Core;

namespace ArcCreate.ChainConveyors.Packages;

internal sealed class ChainRoute
{
    internal const int Lifetime = 100;
    private const int PortLifetime = 20;
    private const int LastResort = 1000;

    private ChainRoute(string address, int distance, BlockPos next, int timeLeft, bool isEnd)
    {
        Address = address;
        Distance = distance;
        Next = next;
        TimeLeft = timeLeft;
        IsEnd = isEnd;
    }

    internal string Address { get; }
    internal int Distance { get; }
    internal BlockPos Next { get; }
    internal int TimeLeft { get; set; }
    internal bool IsEnd { get; }

    internal static ChainRoute ToPort(string address, BlockPos next)
    {
        return new ChainRoute(address, address == PackageAddress.Anything ? LastResort : 0, next, PortLifetime, true);
    }

    internal ChainRoute From(BlockPos neighbour) => new(Address, Distance + 1, neighbour, Lifetime, false);
}
