using Arc.Api.Transfer;
using ArcCreate.Packages.Orders;

namespace ArcCreate.Packages.Packagers;

internal interface IUnpackTarget
{
    IStorage<ItemVariant> FindIntake(PackageOrder order);
    void FinishUnpacking(PackageOrder order);
}
