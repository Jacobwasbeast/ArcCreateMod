using System;
using ArcCreate.Belts;
using ArcCreate.ChainConveyors;
using ArcCreate.Fluids.Pipes;
using ArcCreate.Packages;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Redstone.Detectors;

public sealed class SmartObserverBlockEntity : DetectorBlockEntity
{
    private const string TimeTag = "TurnOff";
    private const int ContentTicks = 6;
    private const int FunnelTicks = 4;
    private const int BlockTicks = 3;
    private const float CentreReach = 0.45f;

    private readonly Predicate<ItemInstance> _accepts;
    private readonly StoredItems _items = new();
    private readonly StoredFluids _fluids = new();
    private bool _isSustained;
    private int _ticksLeft;
    private Block _seenBlock;
    private ItemInstance _seenItem;

    public SmartObserverBlockEntity()
    {
        _accepts = Filter.Accepts;
    }

    private BlockPos Watched => Pos.Relative(DetectorBlock.TargetOf(Level.GetBlockState(Pos)));

    public override ulong GetType() => CreateDetectors.ObserverType.GetGameType();

    internal StoredItems FindItems()
    {
        _items.Find(Level, Watched);
        return _items.Exist ? _items : null;
    }

    internal ItemInstance FindPackage()
    {
        if (Level.GetBlockEntity(Watched) is ChainConveyorBlockEntity conveyor)
            return conveyor.Boxes.FindLooping(_accepts);
        return FindItems()?.FindFirst(stack => PackageItem.IsPackage(stack) && Filter.Accepts(stack)) ??
               ItemInstance.Empty;
    }

    internal StoredFluids FindFluids()
    {
        _fluids.Find(Level, Watched);
        return _fluids.Exist ? _fluids : null;
    }

    internal void OnFunnelMoved(ItemInstance stack)
    {
        if (Filter.Accepts(stack))
            Activate(FunnelTicks);
    }

    public override void Tick()
    {
        BlockState state = Level.GetBlockState(Pos);
        if (Level.IsClientSide || state.GetBlock() is not SmartObserverBlock)
            return;
        if (_ticksLeft > 0 && --_ticksLeft == 0)
            Level.AddToTickNextTick(Pos, state.GetBlock(), 1);
        BlockPos target = Pos.Relative(DetectorBlock.TargetOf(state));
        if (!Level.HasChunkAt(target))
            return;
        if (MatchesBlock(Level.GetBlockState(target).GetBlock()))
            Activate(BlockTicks);
        else if (SeesContent(target))
            Activate(ContentTicks);
    }

    public override BlockEntity Clone()
    {
        var copy = new SmartObserverBlockEntity { _ticksLeft = _ticksLeft };
        copy.Filter.Set(Filter.Item);
        Clone(copy);
        return copy;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        _ticksLeft = tag.GetInt(TimeTag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        tag.PutInt(TimeTag, _ticksLeft);
        return base.Save(tag);
    }

    protected override void OnFilterChanged() => _items.Forget();

    private bool MatchesBlock(Block block)
    {
        if (Filter.Item.IsEmpty())
            return false;
        if (_seenBlock != block)
        {
            _seenBlock = block;
            _seenItem = new ItemInstance(block);
        }

        return !_seenItem.IsEmpty() && Filter.Accepts(_seenItem);
    }

    private bool SeesContent(BlockPos target)
    {
        BlockEntity watched = Level.GetBlockEntity(target);
        if (watched is IItemCarrier carrier)
            return _ticksLeft != ContentTicks && carrier.HasCentred(CentreReach, _accepts);
        if (watched is ChainConveyorBlockEntity conveyor)
            return !conveyor.Boxes.FindLooping(_accepts).IsEmpty();
        if (watched is IPipe pipe)
            return SeesFlow(pipe.Flow);
        return SeesItems(target) || SeesFluids(target);
    }

    private bool SeesFlow(PipeFlow flow)
    {
        foreach (PipeConnection side in flow.Sides)
            if (side is { Arriving: { IsBlank: false } fluid } && Filter.Accepts(fluid))
                return true;
        return false;
    }

    private bool SeesItems(BlockPos target)
    {
        _items.Find(Level, target);
        if (!_items.Exist)
            return false;
        if (_items.AreUnchanged)
        {
            if (_isSustained)
                _ticksLeft = ContentTicks;
            return false;
        }

        _items.Remember();
        _isSustained = _items.Hold(_accepts);
        return _isSustained;
    }

    private bool SeesFluids(BlockPos target)
    {
        _fluids.Find(Level, target);
        return _fluids.Exist && _fluids.Hold(Filter);
    }

    private void Activate(int ticks)
    {
        _ticksLeft = ticks;
        BlockState state = Level.GetBlockState(Pos);
        if (!SmartObserverBlock.IsPowered(state))
            Level.SetBlockAndUpdate(Pos, SmartObserverBlock.SetPowered(state, true));
    }
}
