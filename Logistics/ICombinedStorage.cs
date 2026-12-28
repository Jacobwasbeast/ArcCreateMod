using System.Collections.Generic;
using Arc.Api.Transfer;

namespace ArcCreate.Logistics;

internal interface ICombinedStorage : IStorage<ItemVariant>
{
    int PartCount { get; }

    void GetPartViews(int part, Transaction transaction, List<IStorageView<ItemVariant>> views);
}
