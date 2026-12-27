using Arc.Api.Transfer;

namespace ArcCreate.Fluids.Pipes;

internal abstract class PipeEnd
{
    internal static PipeEnd Blocked { get; } = new BlockedEnd();

    internal virtual bool IsReservoir => false;
    internal virtual IStorage<FluidVariant> Storage => null;
    internal virtual PipeConnection Beyond => null;

    internal virtual FluidVariant Offer(PipeFlow taker) => FluidVariant.Blank;

    internal virtual void Meet(FluidVariant fluid)
    {
    }
}
