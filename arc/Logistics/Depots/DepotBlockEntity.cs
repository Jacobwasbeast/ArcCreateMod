using System;
using System.Collections.Generic;
using Arc.Api.BlockEntities;
using Arc.Api.Util;
using ArcCreate.Belts;
using ArcCreate.Fans;
using ArcCreate.Fans.Treatments;
using ArcCreate.Machines;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Logistics.Depots;

public sealed class DepotBlockEntity : BlockEntity, IBlockEntityClientSerializable, ITickable, IBeltTarget, IAirTarget,
    IItemCarrier
{
    private const string ItemTag = "HeldItem";
    private const string OutputTag = "OutputBuffer";
    private const float Middle = 0.5f;
    private const float HandPlace = 0.25f;
    private const float Centred = 1.0f / 16.0f;
    private const float Turning = 1.0f / 32.0f;
    private const float Resting = 1.0f / 512.0f;
    private const float Approach = 0.25f;
    private const float SlideVolume = 0.125f;
    private const float SlidePitch = 1.5f;
    private const float PlopVolume = 0.25f;
    private const float PlopPitch = 1.25f;
    private const float PickupVolume = 0.2f;
    private const float SoundRange = 16.0f;
    private const int SignalRange = 14;

    private readonly List<ItemInstance> _results = new();
    private readonly Action<ItemInstance> _drop;
    private bool _changed;

    public DepotBlockEntity()
    {
        Container = new DepotContainer(this, () => _changed = true);
        _drop = stack => Block.PopResource(Level, Pos, stack);
    }

    internal static ItemInstance LoadHeld(CompoundTag tag)
    {
        return tag.Contains(ItemTag) ? BeltItem.Load(tag.GetCompound(ItemTag)).Stack : ItemInstance.Empty;
    }

    internal static void SaveHeld(CompoundTag tag, ItemInstance stack, Random random)
    {
        if (stack.IsEmpty())
        {
            tag.Remove(ItemTag);
            return;
        }

        BeltItem item;
        if (tag.Contains(ItemTag))
        {
            item = BeltItem.Load(tag.GetCompound(ItemTag));
            item.Stack = stack;
        }
        else
        {
            item = new BeltItem(stack, random);
            item.PlaceAt(Middle);
        }

        tag.Put(ItemTag, item.Save());
    }

    internal DepotContainer Container { get; }
    internal BeltItem Item { get; private set; }
    internal ItemInstance HeldStack => Item?.Stack ?? ItemInstance.Empty;
    internal bool IsEmpty => Item == null && !Container.HasOutput;

    internal int Signal
    {
        get
        {
            float count = 0.0f;
            for (uint i = 0; i < Container.GetContainerSize(); i++)
                count += Container.GetItem(i).GetCount();
            int limit = Item == null ? Container.GetMaxStackSize() : HeldStack.GetMaxStackSize();
            return count == 0.0f ? 0 : Math.Min((int)(count / limit * SignalRange) + 1, SignalRange + 1);
        }
    }

    public override ulong GetType() => CreateMod.DepotType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new DepotBlockEntity();
        Clone(copy);
        return copy;
    }

    public bool CarriesFunnels => true;

    public bool AcceptsFrom(Direction movement) => true;

    public bool CanReceive(Direction movement) => IsEmpty;

    public int CountRoom(ItemInstance stack, Direction movement) => CanReceive(movement) ? stack.GetCount() : 0;

    public void Receive(BeltItem item, Direction movement)
    {
        if (!CanReceive(movement))
            return;
        bool slides = movement.Axis != DirectionAxis.Y;
        Item = item.TakeOver();
        Item.IsHeld = false;
        Item.Place(0, movement, slides ? 0.0f : Middle);
        _changed = true;
        PlaySound(slides);
    }

    internal void SetStack(ItemInstance stack)
    {
        if (stack.IsEmpty())
            Item = null;
        else if (Item != null)
            Item.Stack = stack;
        else
            Receive(new BeltItem(stack, Level.Random), Direction.Down);
        _changed = true;
    }

    internal void GiveItems(Player player)
    {
        bool taken = Item != null;
        if (taken)
            MachineItems.Give(player, Level, Item.Stack);
        Item = null;
        taken |= Container.TakeResults(stack => MachineItems.Give(player, Level, stack));
        if (taken)
            Level.PlaySound(null, Pos, SoundEvents.ItemPickup, SoundSource.Players, PickupVolume,
                1.0f + Level.Random.NextFloat(), SoundRange);
        _changed = true;
    }

    internal void Put(ItemInstance stack, Direction movement)
    {
        Item = new BeltItem(stack, Level.Random);
        Item.Place(0, movement, HandPlace);
        _changed = true;
        PlaySound(true);
    }

    internal void DropItems()
    {
        if (Item != null)
            _drop(Item.Stack);
        Item = null;
        Container.TakeResults(_drop);
    }

    bool IItemCarrier.HasCentred(float reach, Predicate<ItemInstance> accepts)
    {
        return Item != null && Middle - Item.Position <= reach && accepts(Item.Stack);
    }

    ItemInstance IItemCarrier.TakeCentred(Predicate<ItemInstance> accepts)
    {
        if (Item == null || !accepts(Item.Stack))
            return ItemInstance.Empty;
        ItemInstance stack = Item.Stack;
        Item = null;
        _changed = true;
        return stack;
    }

    void IAirTarget.Treat(AirTreatment treatment)
    {
        if (Item == null)
            return;
        if (Level.IsClientSide)
        {
            treatment.ShowOnItem(Level, Pos.X + 0.5, Pos.Y + 1.0, Pos.Z + 0.5);
            return;
        }

        _results.Clear();
        if (!Item.Treat(Level, treatment, _results))
            return;
        BeltItem treated = Item;
        Item = null;
        AddResults(treated);
    }

    public override void Tick()
    {
        if (Item != null && Slide() && !Level.IsClientSide && !FeedFunnel())
            Process();
        if (!_changed || Level.IsClientSide)
            return;
        _changed = false;
        Level.BlockEntityChanged(Pos, this);
        Level.UpdateNeighbourForOutputSignal(Pos, Level.GetBlockState(Pos).GetBlock());
        this.Sync();
    }

    private bool Slide()
    {
        Item.Remember();
        float left = Middle - Item.Position;
        if (left > Resting)
        {
            if (left > Turning && !BeltItem.IsUpright(Item.Stack))
                Item.Turn();
            Item.StopAt(Item.Position + left * Approach);
        }

        return left < Centred;
    }

    private bool FeedFunnel()
    {
        if (BeltFunnels.FindTaker(Level, Pos.Above(), null) is not { } funnel)
            return false;
        bool fed = Container.GiveResult(funnel.Insert);
        if (!fed && funnel.Insert(Item.Stack))
        {
            fed = true;
            if (Item.Stack.IsEmpty())
                Item = null;
        }

        _changed |= fed;
        return fed;
    }

    private void Process()
    {
        if (Level.GetBlockEntity(Pos.Above(2)) is not IBeltProcessor processor)
        {
            Release();
            return;
        }

        if (!Item.IsHeld)
        {
            if (BeltFunnels.IsBlocked(Level, Pos.Above()) || !processor.Catch(Item.Stack))
                return;
            Item.IsHeld = true;
            _changed = true;
            return;
        }

        _results.Clear();
        if (!processor.Hold(Item.Stack, _results))
        {
            Release();
            return;
        }

        if (_results.Count == 0)
            return;
        BeltItem worked = Item;
        if (worked.Stack.IsEmpty())
            Item = null;
        else
            worked.Air = null;
        AddResults(worked);
        Item.IsHeld = true;
    }

    private void Release()
    {
        if (!Item.IsHeld)
            return;
        Item.IsHeld = false;
        _changed = true;
    }

    private void AddResults(BeltItem from)
    {
        foreach (ItemInstance result in _results)
        {
            if (Item == null)
            {
                Item = from.MakeResult(result, Level.Random);
                Item.PlaceAt(Middle);
                continue;
            }

            Container.AddResult(result);
            if (!result.IsEmpty())
                _drop(result);
        }

        _changed = true;
    }

    private void PlaySound(bool slides)
    {
        if (slides)
            Level.PlaySound(null, Pos, SoundEvents.SandBreak, SoundSource.Blocks, SlideVolume, SlidePitch, SoundRange);
        else
            Level.PlaySound(null, Pos, SoundEvents.ItemframeAddItem, SoundSource.Blocks, PlopVolume, PlopPitch,
                SoundRange);
    }

    public void FromClientTag(CompoundTag tag) => Read(tag);

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        Write(tag);
        return tag;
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

    private void Read(CompoundTag tag)
    {
        Container.Load(tag.GetCompound(OutputTag));
        Item = tag.Contains(ItemTag) ? BeltItem.Load(tag.GetCompound(ItemTag)) : null;
    }

    private void Write(CompoundTag tag)
    {
        tag.Put(OutputTag, Container.Save());
        if (Item != null)
            tag.Put(ItemTag, Item.Save());
    }
}
