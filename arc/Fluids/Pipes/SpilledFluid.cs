using System;
using System.Collections.Generic;
using Arc.Api.Transfer;
using ArcCreate.Advancements;
using ArcCreate.Fluids.Liquids;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Fluids.Pipes;

internal sealed class SpilledFluid : SnapshotParticipant<(FluidVariant Fluid, long Amount, bool Drains, bool Pulls)>,
    IStorage<FluidVariant>, IStorageView<FluidVariant>
{
    private const long Evaporation = PipeNetwork.TransferInterval * FluidUnits.Smallest;
    private const string AmountTag = "Amount";
    private const string PullsTag = "Pulls";

    private readonly PipeFlow _pipe;
    private readonly BlockPos _pos;
    private readonly AABB _reach;
    private FluidVariant _fluid = FluidVariant.Blank;
    private long _amount;
    private bool _drains;
    private bool _pulls;

    internal SpilledFluid(PipeFlow pipe, Direction side)
    {
        _pipe = pipe;
        _pos = pipe.Pos.Relative(side);
        int depth = side == Direction.Down ? 2 : 1;
        _reach = new AABB(_pos.X, _pos.Y - depth, _pos.Z, _pos.X + 1.0, _pos.Y + 1.0, _pos.Z + 1.0);
    }

    public FluidVariant Resource => _amount > 0 ? _fluid : WorldFluid.At(_pipe.Level, _pos);
    public long Amount => _amount > 0 ? _amount : Resource.IsBlank ? 0 : WorldFluid.AmountAt(_pipe.Level, _pos);
    public long Capacity => FluidConstants.Bucket;

    public long Insert(FluidVariant resource, long maxAmount, Transaction transaction)
    {
        if (!WorldFluid.CanSpill(_pipe.Level, _pos, resource))
            return 0;
        bool evaporates = resource.Fluid is StoredFluidBlock;
        long held = !evaporates && _fluid.Equals(resource) ? _amount : 0;
        long inserted = Math.Min(maxAmount, evaporates ? Evaporation : FluidConstants.Bucket - held);
        if (inserted <= 0)
            return 0;
        UpdateSnapshots(transaction);
        _fluid = resource;
        _amount = evaporates ? 0 : held + inserted;
        _pulls = false;
        return inserted;
    }

    public long Extract(FluidVariant resource, long maxAmount, Transaction transaction)
    {
        bool drains = _amount == 0;
        if (_drains && drains || !Resource.Equals(resource) || maxAmount <= 0)
            return 0;
        UpdateSnapshots(transaction);
        if (drains)
        {
            _drains = true;
            _fluid = resource;
            _amount = WorldFluid.AmountAt(_pipe.Level, _pos);
        }

        long extracted = Math.Min(maxAmount, _amount);
        _amount -= extracted;
        _pulls = true;
        return extracted;
    }

    public void GetViews(Transaction transaction, List<IStorageView<FluidVariant>> views) => views.Add(this);

    protected override (FluidVariant Fluid, long Amount, bool Drains, bool Pulls) CreateSnapshot()
    {
        return (_fluid, _amount, _drains, _pulls);
    }

    protected override void ReadSnapshot((FluidVariant Fluid, long Amount, bool Drains, bool Pulls) snapshot)
    {
        (_fluid, _amount, _drains, _pulls) = snapshot;
    }

    protected override void OnFinalCommit()
    {
        Level level = _pipe.Level;
        _pipe.MarkUnsaved();
        if (_drains)
        {
            _drains = false;
            if (_fluid.Fluid == CreateFluids.Honey)
                _pipe.AwardBuilder(CopperAdvancements.HoneyDrain);
            else if (_fluid.Fluid == Blocks.Water)
                _pipe.AwardBuilder(CopperAdvancements.WaterSupply);
            WorldFluid.Take(level, _pos);
        }

        if (_pulls)
            return;
        SpillEffects.Apply(level, _reach, _fluid);
        if (_amount < FluidConstants.Bucket)
            return;
        if (WorldRules.IsOn(level, WorldRules.PipesPlaceFluid))
            WorldFluid.Spill(level, _pos, _fluid);
        _amount = 0;
    }

    internal void Load(CompoundTag tag)
    {
        _fluid = FluidTags.Load(tag);
        _amount = _fluid.IsBlank ? 0 : tag.GetLong(AmountTag);
        _pulls = tag.GetBoolean(PullsTag);
    }

    internal CompoundTag Save()
    {
        CompoundTag tag = FluidTags.Save(_amount > 0 ? _fluid : FluidVariant.Blank);
        tag.PutLong(AmountTag, _amount);
        tag.PutBoolean(PullsTag, _pulls);
        return tag;
    }
}
