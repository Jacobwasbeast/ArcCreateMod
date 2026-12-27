using System;
using Arc.Api.Transfer;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Fluids;

public sealed class FluidCell : SingleVariantStorage<FluidVariant>
{
    private const string FluidTag = "Fluid";
    private const string AmountTag = "Amount";
    private const string DataTag = "Data";

    private readonly Action _changed;
    private long _limit;

    internal FluidCell(long limit, Action changed) : base(FluidVariant.Blank, limit)
    {
        _limit = limit;
        _changed = changed;
    }

    internal bool IsEmpty => Amount == 0;
    internal float Fill => (float)Amount / _limit;

    protected override long GetCapacity(FluidVariant resource) => _limit;

    protected override void OnFinalCommit() => _changed();

    internal void Resize(long limit)
    {
        _limit = limit;
        Set(Resource, Amount);
    }

    internal void Set(FluidVariant fluid, long amount)
    {
        long kept = fluid.IsBlank ? 0 : Math.Min(amount, _limit);
        ReadSnapshot(kept > 0 ? (fluid, kept) : (FluidVariant.Blank, 0));
    }

    internal void Load(CompoundTag tag)
    {
        string name = tag.GetString(FluidTag);
        if (name.Length > 0 && Block.BlockRegistry.Get(new ResourceLocation(name)) is LiquidBlock fluid)
            Set(FluidVariant.Of(fluid, tag.Contains(DataTag) ? tag.GetCompound(DataTag) : null),
                tag.GetLong(AmountTag));
        else
            Set(FluidVariant.Blank, 0);
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        if (IsEmpty)
            return tag;
        tag.PutString(FluidTag, Block.BlockRegistry.GetKey(Resource.Fluid).ToString());
        tag.PutLong(AmountTag, Amount);
        if (Resource.Tag is { } data)
            tag.Put(DataTag, data);
        return tag;
    }
}
