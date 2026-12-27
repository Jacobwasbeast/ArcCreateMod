using System.Collections.Generic;
using ArcCreate.Stock.Networks;
using ConsolesForever.Core;

namespace ArcCreate.Packages.Packagers;

internal interface IPackagerFixture
{
    bool IsOn(BlockPos packager);

    void CollectPromises(ICollection<PromiseQueue> queues);
}
