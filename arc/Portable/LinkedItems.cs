using System.Collections.Generic;
using Arc.Api.Transfer;
using ArcCreate.Logistics;

namespace ArcCreate.Portable;

internal sealed class LinkedItems : LinkedStorage<ItemVariant>, ICombinedStorage
{
    internal LinkedItems(InterfaceBlockEntity portable) : base(portable)
    {
    }

    public int PartCount => CanTransfer() ? ((ICombinedStorage)Source).PartCount : 0;

    public void GetPartViews(int part, Transaction transaction, List<IStorageView<ItemVariant>> views)
    {
        ((ICombinedStorage)Source).GetPartViews(part, transaction, views);
    }
}
