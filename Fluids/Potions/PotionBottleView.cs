using Arc.Api.Transfer;

namespace ArcCreate.Fluids.Potions;

internal sealed class PotionBottleView : IStorageView<FluidVariant>
{
    private readonly PotionBottleStorage _bottle;

    internal PotionBottleView(PotionBottleStorage bottle, FluidVariant fluid)
    {
        _bottle = bottle;
        Resource = fluid;
    }

    public FluidVariant Resource { get; }
    public long Amount => PotionFluid.BottleAmount;
    public long Capacity => PotionFluid.BottleAmount;

    public long Extract(FluidVariant resource, long maxAmount, Transaction transaction)
    {
        return _bottle.Extract(resource, maxAmount, transaction);
    }
}
