using ArcCreate.Logistics.Filters;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;

namespace ArcCreate.Logistics.Crates;

public sealed class CreativeCrateBlockEntity : BlockEntity, IFiltered
{
    internal const string FilterTag = "Filter";
    private const float SlotHeight = 13.5f;

    private readonly ItemFilter _filter = new(FilterTag);
    private readonly CrateContainer _container;

    public CreativeCrateBlockEntity()
    {
        _container = new CrateContainer(_filter);
    }

    internal IWorldlyContainer Container => _container;

    public override ulong GetType() => CreateLogistics.CreativeCrateType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new CreativeCrateBlockEntity();
        Clone(copy);
        return copy;
    }

    FilterSlot? IFiltered.FindFilterSlot(Direction side)
    {
        return side == Direction.UP ? FilterSlot.Centred(side, SlotHeight, Direction.North) : null;
    }

    ItemFilter IFiltered.FindFilter(Direction side) => _filter;

    void IFiltered.OnFilterChanged() => _container.SetChanged();

    public void FromClientTag(CompoundTag tag) => _filter.Load(tag);

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        _filter.Save(tag);
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        _filter.Load(tag);
        _container.SetChanged();
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        _filter.Save(tag);
        return tag;
    }
}
