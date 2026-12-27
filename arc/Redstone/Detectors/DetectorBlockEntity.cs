using Arc.Api.BlockEntities;
using Arc.Api.Util;
using ArcCreate.Logistics.Filters;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Redstone.Detectors;

public abstract class DetectorBlockEntity : BlockEntity, ITickable, IFiltered, IBlockEntityClientSerializable
{
    internal ItemFilter Filter { get; } = new("Filter");

    public void SetFilter(ItemInstance item)
    {
        Filter.Set(item);
        OnFilterChanged();
        Update();
    }

    public abstract override void Tick();

    public virtual void FromClientTag(CompoundTag tag) => Filter.Load(tag);

    public virtual CompoundTag ToClientTag(CompoundTag tag)
    {
        Filter.Save(tag);
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Filter.Load(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        Filter.Save(tag);
        return base.Save(tag);
    }

    protected abstract void OnFilterChanged();

    protected void Update()
    {
        Level.BlockEntityChanged(Pos, this);
        this.Sync();
    }
}
