using Arc.Api.Transfer;
using ArcCreate.Logistics.Filters;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Fluids.Pipes;

public sealed class SmartPipeBlockEntity : BasePipeBlockEntity, IFiltered
{
    private const string FilterTag = "Filter";

    internal ItemFilter Filter { get; } = new(FilterTag);

    public override ulong GetType() => CreatePipes.SmartType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new SmartPipeBlockEntity();
        Clone(copy);
        return copy;
    }

    protected override bool LetsIn(FluidVariant fluid) => Filter.Accepts(fluid);

    FilterSlot? IFiltered.FindFilterSlot(Direction side)
    {
        BlockState state = Level.GetBlockState(Pos);
        return state.GetBlock() is SmartPipeBlock ? SmartPipeSlot.Find(state) : null;
    }

    ItemFilter IFiltered.FindFilter(Direction side) => Filter;

    void IFiltered.OnFilterChanged() => PipePropagator.Rebuild(Level, Pos);

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        Filter.Load(tag);
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        Filter.Save(tag);
        return base.ToClientTag(tag);
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Filter.Load(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        Filter.Save(tag);
        return tag;
    }
}
