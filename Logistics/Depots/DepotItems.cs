using System;
using System.Collections.Generic;
using Arc.Api.BlockEntities;
using ArcCreate.Belts;
using ArcCreate.Fans.Treatments;
using ArcCreate.Logistics.Funnels;
using ArcCreate.Machines;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Logistics.Depots;

internal class DepotItems
{
    protected const int FullStack = 64;
    private const string ItemTag = "HeldItem";
    private const string OutputTag = "OutputBuffer";
    private const string IncomingTag = "Incoming";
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

    private readonly BlockEntity _entity;
    private readonly List<ItemInstance> _results = new();
    private readonly Action<ItemInstance> _drop;
    private bool _changed;

    internal DepotItems(BlockEntity entity)
    {
        _entity = entity;
        Container = new DepotContainer(this, () => _changed = true);
        _drop = stack => Block.PopResource(Level, Pos, stack);
    }

    internal DepotContainer Container { get; }
    internal BeltItem Item { get; private protected set; }
    internal virtual int StackLimit => FullStack;
    internal ItemInstance HeldStack => Item?.Stack ?? ItemInstance.Empty;
    internal bool IsEmpty => Item == null && !Container.HasOutput;
    internal bool CanReceive => IsOpen && (Merges || IsEmpty);
    protected virtual bool IsOpen => true;
    protected virtual bool Merges => false;
    internal List<BeltItem> Incoming { get; } = new();
    protected Level Level => _entity.Level;
    protected BlockPos Pos => _entity.Pos;

    internal int Count
    {
        get
        {
            int count = 0;
            for (uint i = 0; i < Container.GetContainerSize(); i++)
                count += Container.GetItem(i).GetCount();
            return count;
        }
    }

    internal int Signal
    {
        get
        {
            int count = Count;
            int limit = Item == null ? StackLimit : Math.Min(StackLimit, HeldStack.GetMaxStackSize());
            return count == 0 ? 0 : Math.Min((int)((float)count / limit * SignalRange) + 1, SignalRange + 1);
        }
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

    protected virtual bool Accepts(ItemInstance stack) => true;

    protected virtual bool FeedsFunnel(Direction facing) => true;

    internal bool CanMerge(ItemInstance stack)
    {
        return CanReceive && Accepts(stack) && Incoming.Count == 0 && !Container.HasOutput &&
               (Item == null || SimpleContainer.IsSameItem(Item.Stack, stack));
    }

    internal int CountRoom(ItemInstance stack)
    {
        if (!CanReceive || !Accepts(stack) || Item != null && !SimpleContainer.IsSameItem(Item.Stack, stack))
            return 0;
        if (!Merges)
            return stack.GetCount();
        int room = Math.Min(StackLimit, stack.GetMaxStackSize()) - Count;
        foreach (BeltItem item in Incoming)
            room -= item.Stack.GetCount();
        return Math.Clamp(room, 0, stack.GetCount());
    }

    internal void Receive(BeltItem item, Direction movement)
    {
        int room = CountRoom(item.Stack);
        if (room == 0)
            return;
        bool slides = movement.Axis != DirectionAxis.Y;
        BeltItem taken = item.TakeOver(room);
        taken.IsHeld = false;
        taken.Place(0, movement, slides ? 0.0f : Middle);
        if (Item == null)
            Item = taken;
        else
            Incoming.Add(taken);
        _changed = true;
        if (!Merges)
            PlaySound(slides);
    }

    internal void SetStack(ItemInstance stack)
    {
        _changed = true;
        if (stack.IsEmpty())
        {
            Item = null;
            return;
        }

        if (Item != null)
        {
            Item.Stack = stack;
            return;
        }

        Item = new BeltItem(stack, Level.Random);
        Item.PlaceAt(Middle);
        if (!Merges)
            PlaySound(false);
    }

    internal bool Use(Player player, InteractionHand hand)
    {
        if (!IsOpen)
            return false;
        ItemInstance held = player.GetItemInHand(hand);
        GiveItems(player);
        if (held.IsEmpty() || !Accepts(held))
            return true;
        player.SetItemInHand(hand, ItemInstance.Empty);
        Item = new BeltItem(held, Level.Random);
        Item.Place(0, player.GetDirection(), HandPlace);
        PlaySound(true);
        return true;
    }

    internal void DropAll()
    {
        if (Item != null)
            _drop(Item.Stack);
        Item = null;
        foreach (BeltItem item in Incoming)
            _drop(item.Stack);
        Incoming.Clear();
        Container.TakeResults(_drop);
    }

    internal bool HasCentred(float reach, Predicate<ItemInstance> accepts)
    {
        return Item != null && Middle - Item.Position <= reach && accepts(Item.Stack);
    }

    internal ItemInstance TakeCentred(Predicate<ItemInstance> accepts)
    {
        if (Item == null || !accepts(Item.Stack))
            return ItemInstance.Empty;
        ItemInstance stack = Item.Stack;
        Item = null;
        _changed = true;
        return stack;
    }

    internal bool Treat(AirTreatment treatment)
    {
        if (Item == null)
            return false;
        if (Level.IsClientSide)
        {
            treatment.ShowOnItem(Level, Pos.X + 0.5, Pos.Y + 1.0, Pos.Z + 0.5);
            return false;
        }

        _results.Clear();
        if (!Item.Treat(Level, treatment, _results))
            return false;
        BeltItem treated = Item;
        Item = null;
        AddResults(treated);
        return true;
    }

    internal void Tick()
    {
        for (int i = Incoming.Count - 1; i >= 0; i--)
            if (Slide(Incoming[i]) && !Level.IsClientSide)
                Settle(i);
        if (Item != null && Slide(Item) && !Level.IsClientSide && !FeedFunnel())
            Process();
    }

    internal bool Flush()
    {
        if (!_changed)
            return false;
        _changed = false;
        Level.BlockEntityChanged(Pos, _entity);
        Level.UpdateNeighbourForOutputSignal(Pos, Level.GetBlockState(Pos).GetBlock());
        ((IBlockEntityClientSerializable)_entity).Sync();
        return true;
    }

    internal void Load(CompoundTag tag)
    {
        Container.Load(tag.GetCompound(OutputTag));
        Item = tag.Contains(ItemTag) ? BeltItem.Load(tag.GetCompound(ItemTag)) : null;
        Incoming.Clear();
        ListTag incoming = tag.GetList(IncomingTag, Tag.TagCompound);
        for (int i = 0; i < incoming.Size(); i++)
            Incoming.Add(BeltItem.Load(incoming.GetCompound(i)));
    }

    internal void Save(CompoundTag tag)
    {
        tag.Put(OutputTag, Container.Save());
        if (Item != null)
            tag.Put(ItemTag, Item.Save());
        if (Incoming.Count == 0)
            return;
        var incoming = new ListTag();
        foreach (BeltItem item in Incoming)
            incoming.Add(item.Save());
        tag.Put(IncomingTag, incoming);
    }

    protected void MarkChanged() => _changed = true;

    private static bool Slide(BeltItem item)
    {
        item.Remember();
        float left = Middle - item.Position;
        if (left > Resting)
        {
            if (left > Turning && !BeltItem.IsUpright(item.Stack))
                item.Turn();
            item.StopAt(item.Position + left * Approach);
        }

        return left < Centred;
    }

    private void Settle(int index)
    {
        BeltItem item = Incoming[index];
        Incoming.RemoveAt(index);
        if (Item == null)
            Item = item;
        else if (SimpleContainer.IsSameItem(Item.Stack, item.Stack))
            Item.Stack.Grow(item.Stack.GetCount());
        else
            _drop(item.Stack);
        _changed = true;
    }

    private void GiveItems(Player player)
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

    private bool FeedFunnel()
    {
        if (BeltFunnels.FindTaker(Level, Pos.Above(), null) is not { } funnel ||
            !FeedsFunnel(BaseFunnelBlock.FindFacing(Level.GetBlockState(Pos.Above()))))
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
}
