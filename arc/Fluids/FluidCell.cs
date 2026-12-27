using System;
using Arc.Api.Transfer;
using ConsolesForever.Nbt;

namespace ArcCreate.Fluids;

public sealed class FluidCell : SingleVariantStorage<FluidVariant>
{
    private const string AmountTag = "Amount";
    private const int LowestSignal = 1;
    private const int SignalRange = 14;

    private readonly Action _changed;
    private long _limit;

    internal FluidCell(long limit, Action changed) : base(FluidVariant.Blank, limit)
    {
        _limit = limit;
        _changed = changed;
    }

    internal bool IsEmpty => Amount == 0;
    internal float Fill => (float)Amount / _limit;
    internal int Signal => IsEmpty ? 0 : (int)(Fill * SignalRange) + LowestSignal;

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

    internal void Load(CompoundTag tag) => Set(FluidTags.Load(tag), tag.GetLong(AmountTag));

    internal CompoundTag Save()
    {
        CompoundTag tag = FluidTags.Save(Resource);
        if (!IsEmpty)
            tag.PutLong(AmountTag, Amount);
        return tag;
    }
}
