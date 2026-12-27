using System.Collections.Generic;
using ConsolesForever.Core;

namespace ArcCreate.Stock.Networks;

internal interface IStockNode
{
    long? FindNetwork(float hitX, float hitY, float hitZ);

    void AddOutlines(long network, List<AABB> boxes);
}
