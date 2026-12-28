using System;
using System.Collections.Generic;
using Arc.Api.Transfer;
using ArcCreate.Fluids.Liquids;
using ConsolesForever.Nbt;

namespace ArcCreate.Fluids.Hoses;

internal sealed class HoseTank : SnapshotParticipant<(FluidVariant Fluid, long Amount, bool Pulls, bool Deposits)>,
    IStorage<FluidVariant>, IStorageView<FluidVariant>
{
    private const string AmountTag = "Amount";
    private const long Bucket = FluidConstants.Bucket;
    private const long Limit = Bucket * 3 / 2;

    private readonly HosePulleyBlockEntity _pulley;
    private readonly PoolDrain _drain;
    private readonly PoolFill _fill;
    private FluidVariant _fluid = FluidVariant.Blank;
    private long _amount;
    private bool _pulls;
    private bool _deposits;

    internal HoseTank(HosePulleyBlockEntity pulley, PoolDrain drain, PoolFill fill)
    {
        _pulley = pulley;
        _drain = drain;
        _fill = fill;
    }

    public FluidVariant Resource => _amount > 0 ? _fluid : FindPooled();
    public long Amount => _amount > 0 ? _amount : Resource.IsBlank ? 0 : Bucket;
    public long Capacity => Limit;

    public long Insert(FluidVariant resource, long maxAmount, Transaction transaction)
    {
        if (resource.Fluid is StoredFluidBlock || maxAmount <= 0 || _amount > 0 && !_fluid.Equals(resource))
            return 0;
        bool deposits = !_deposits && !_pulls && !_pulley.IsMoving && maxAmount + _amount >= Bucket &&
                        _fill.Deposit(resource.Fluid, _pulley.HoseEnd, true);
        long inserted = Math.Min(maxAmount, Math.Max(0, Limit - _amount) + (deposits ? Bucket : 0));
        if (inserted == 0)
            return 0;
        UpdateSnapshots(transaction);
        _fluid = resource;
        _amount += inserted - (deposits ? Bucket : 0);
        _deposits |= deposits;
        return inserted;
    }

    public long Extract(FluidVariant resource, long maxAmount, Transaction transaction)
    {
        if (maxAmount <= 0 || _amount > 0 && !_fluid.Equals(resource))
            return 0;
        bool pulls = !_pulls && !_deposits && _amount < Bucket && FindPooled().Equals(resource);
        long extracted = Math.Min(maxAmount, _amount + (pulls ? Bucket : 0));
        if (extracted == 0)
            return 0;
        UpdateSnapshots(transaction);
        _fluid = resource;
        _amount += (pulls ? Bucket : 0) - extracted;
        _pulls |= pulls;
        return extracted;
    }

    public void GetViews(Transaction transaction, List<IStorageView<FluidVariant>> views) => views.Add(this);

    protected override (FluidVariant Fluid, long Amount, bool Pulls, bool Deposits) CreateSnapshot()
    {
        return (_fluid, _amount, _pulls, _deposits);
    }

    protected override void ReadSnapshot((FluidVariant Fluid, long Amount, bool Pulls, bool Deposits) snapshot)
    {
        (_fluid, _amount, _pulls, _deposits) = snapshot;
    }

    protected override void OnFinalCommit()
    {
        _pulley.SetChanged();
        if (_pulls)
        {
            _pulls = false;
            if (_drain.Pull(_pulley.HoseEnd, false))
                _fill.OnOtherActed();
            else
                _amount = Math.Max(0, _amount - Bucket);
        }

        if (!_deposits)
            return;
        _deposits = false;
        if (_fill.Deposit(_fluid.Fluid, _pulley.HoseEnd, false))
            _drain.OnOtherActed();
        else
            _amount += Bucket;
    }

    private FluidVariant FindPooled()
    {
        return !_pulley.IsMoving && _drain.FindFluid(_pulley.HoseEnd) is { } fluid
            ? FluidVariant.Of(fluid)
            : FluidVariant.Blank;
    }

    internal void Load(CompoundTag tag)
    {
        _fluid = FluidTags.Load(tag);
        _amount = _fluid.IsBlank ? 0 : tag.GetLong(AmountTag);
    }

    internal CompoundTag Save()
    {
        CompoundTag tag = FluidTags.Save(_amount > 0 ? _fluid : FluidVariant.Blank);
        tag.PutLong(AmountTag, _amount);
        return tag;
    }
}
