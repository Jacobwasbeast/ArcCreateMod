using System.Collections.Generic;
using ConsolesForever.Core;

namespace ArcCreate.Fluids.Hoses;

internal sealed class PoolOrder : IComparer<PoolStep>
{
    private readonly bool _isTopFirst;

    internal PoolOrder(bool isTopFirst)
    {
        _isTopFirst = isTopFirst;
    }

    internal BlockPos Root { get; set; }

    public int Compare(PoolStep first, PoolStep second)
    {
        int order = second.Pos.Y.CompareTo(first.Pos.Y);
        if (order == 0)
            order = second.Distance.CompareTo(first.Distance);
        if (order == 0)
            order = second.Pos.DistSqr(Root).CompareTo(first.Pos.DistSqr(Root));
        return _isTopFirst ? order : -order;
    }
}
