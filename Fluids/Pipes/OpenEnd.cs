using Arc.Api.Transfer;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Fluids.Pipes;

internal sealed class OpenEnd : PipeEnd
{
    private readonly PipeFlow _pipe;
    private readonly Direction _side;
    private readonly SpilledFluid _spilled;

    internal OpenEnd(PipeFlow pipe, Direction side)
    {
        _pipe = pipe;
        _side = side;
        _spilled = new SpilledFluid(pipe, side);
    }

    internal override bool IsReservoir => true;
    internal override IStorage<FluidVariant> Storage => _spilled;

    internal override FluidVariant Offer(PipeFlow taker) => _spilled.Resource;

    internal override void Meet(FluidVariant fluid)
    {
        FluidReactions.Spill(_pipe.Level, _pipe.Pos.Relative(_side), fluid);
    }

    internal void Load(CompoundTag tag) => _spilled.Load(tag);

    internal CompoundTag Save() => _spilled.Save();
}
