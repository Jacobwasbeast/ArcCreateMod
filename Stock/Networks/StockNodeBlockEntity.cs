using System.Collections.Generic;
using Arc.Api.BlockEntities;
using ArcCreate.Worlds;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Stock.Networks;

public abstract class StockNodeBlockEntity : BlockEntity, IBlockEntityClientSerializable, IStockNode
{
    private long _network;

    internal long Network
    {
        get
        {
            if (_network != NetworkTag.None || Level == null || Level.IsClientSide)
                return _network;
            do
                _network = Level.Random.NextLong();
            while (_network == NetworkTag.None);
            MarkChanged();
            return _network;
        }
    }

    long? IStockNode.FindNetwork(float hitX, float hitY, float hitZ) => Network;

    void IStockNode.AddOutlines(long network, List<AABB> boxes)
    {
        if (network != Network)
            return;
        BlockState state = Level.GetBlockState(Pos);
        state.GetBlock().GetOutlineAABBs(state, Level, Pos, boxes);
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Read(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        Write(tag);
        return tag;
    }

    public virtual void FromClientTag(CompoundTag tag) => Read(tag);

    public virtual CompoundTag ToClientTag(CompoundTag tag)
    {
        Write(tag);
        return ClientTag.Fit(tag);
    }

    protected virtual void Read(CompoundTag tag) => _network = tag.GetLong(NetworkTag.Name);

    protected virtual void Write(CompoundTag tag) => tag.PutLong(NetworkTag.Name, _network);

    protected void CopyTo(StockNodeBlockEntity copy)
    {
        copy._network = _network;
        Clone(copy);
    }

    protected void MarkChanged()
    {
        Level.BlockEntityChanged(Pos, this);
        this.Sync();
    }
}
