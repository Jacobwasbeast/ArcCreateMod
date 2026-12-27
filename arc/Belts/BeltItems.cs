using System;
using System.Collections.Generic;
using ArcCreate.Fans.Treatments;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Belts;

internal sealed class BeltItems
{
    private const string ItemsTag = "Items";
    private const string ForwardTag = "PositiveOrder";
    private const float Spacing = 1.0f;
    private const float Nudge = 1.0f / 512.0f;
    private const float DropNudge = 1.0f / 16.0f;
    private const float SideOffset = 0.675f;
    private const float Overlap = 0.26f;
    private const float CentreReach = 0.5f;
    private const float TreatReach = 0.51f;
    private const float SlowestEject = 1.0f / 8.0f;
    private const double EjectLift = 1.0 / 8.0;
    private const double EjectHeight = 6.0 / 16.0;

    private readonly BeltBlockEntity _belt;
    private readonly List<BeltItem> _items = new();
    private readonly List<ItemInstance> _results = new();
    private bool _forward;

    internal BeltItems(BeltBlockEntity belt)
    {
        _belt = belt;
    }

    internal List<BeltItem> All => _items;
    private Level Level => _belt.Level;
    private int Length => _belt.Length;

    internal void Tick()
    {
        RemoveEmpty();
        float speed = _belt.MoveSpeed;
        if (speed == 0.0f)
            return;
        if (_forward != speed > 0.0f)
        {
            _forward = !_forward;
            _items.Reverse();
            _belt.MarkItemsChanged();
        }

        BeltEnd? end = null;
        for (int i = 0; i < _items.Count; i++)
            Move(ref i, speed, ref end);
    }

    internal bool CanInsert(int segment, Direction side)
    {
        Direction movement = _belt.MovementFacing;
        if (movement == side.GetOpposite())
            return false;
        float start = segment;
        if (movement != side)
            start += 0.5f;
        else if (!_forward)
            start += 1.0f;
        foreach (BeltItem item in _items)
            if (item.InsertedAt == segment && item.InsertedFrom == side &&
                (_forward ? item.Position <= start + 1.0f : item.Position >= start - 1.0f))
                return false;
        return true;
    }

    internal void Drop(int segment, ItemInstance stack)
    {
        var item = new BeltItem(stack, Level.Random);
        item.Place(segment, Direction.UP, segment + 0.5f + (_forward ? -DropNudge : DropNudge));
        Insert(item);
    }

    internal void Insert(int segment, Direction side, BeltItem item)
    {
        float position = segment + 0.5f - Math.Sign(_belt.MoveSpeed) * DropNudge;
        if (side.Axis != DirectionAxis.Y)
        {
            if (_belt.MovementFacing == side)
            {
                bool arriving = item.LastPosition != 0.0f;
                float overlap = arriving ? Overlap : 0.0f;
                position = _belt.MoveSpeed > 0.0f ? segment - overlap : segment + 1.0f + overlap;
            }
            else
            {
                item.PlaceAside(side.StepZ * SideOffset - side.StepX * SideOffset);
            }
        }

        item.Place(segment, side, position);
        Insert(item);
    }

    internal BeltItem FindAt(int segment)
    {
        foreach (BeltItem item in _items)
            if (item.Position > segment && item.Position <= segment + 1.0f && !item.Stack.IsEmpty())
                return item;
        return null;
    }

    internal void Pin(int segment)
    {
        foreach (BeltItem item in _items)
        {
            if (Math.Abs(segment + 0.5f - item.Position) >= TreatReach)
                continue;
            item.IsPinned = true;
            return;
        }
    }

    internal bool HasNear(float position, float reach, Predicate<ItemInstance> accepts)
    {
        foreach (BeltItem item in _items)
            if (Math.Abs(position - item.Position) < reach && accepts(item.Stack))
                return true;
        return false;
    }

    internal bool TakeNear(float position, float reach, Action<ItemInstance> receive)
    {
        bool taken = false;
        for (int i = _items.Count - 1; i >= 0; i--)
        {
            if (Math.Abs(position - _items[i].Position) >= reach)
                continue;
            receive(_items[i].Stack);
            _items.RemoveAt(i);
            taken = true;
        }

        if (taken)
            _belt.MarkItemsChanged();
        return taken;
    }

    internal ItemInstance TakeOne(float position, Predicate<ItemInstance> accepts)
    {
        for (int i = 0; i < _items.Count; i++)
        {
            ItemInstance stack = _items[i].Stack;
            if (Math.Abs(position - _items[i].Position) >= CentreReach || !accepts(stack))
                continue;
            _items.RemoveAt(i);
            _belt.MarkItemsChanged();
            return stack;
        }

        return ItemInstance.Empty;
    }

    internal bool Treat(int segment, AirTreatment treatment)
    {
        bool isTreated = false;
        for (int i = 0; i < _items.Count; i++)
        {
            BeltItem item = _items[i];
            if (Math.Abs(segment + 0.5f - item.Position) >= TreatReach)
                continue;
            if (Level.IsClientSide)
            {
                Vec3 at = _belt.Path.GetPoint(_belt.Pos, item.Position, Length);
                treatment.ShowOnItem(Level, at.X, at.Y, at.Z);
                continue;
            }

            _results.Clear();
            if (!item.Treat(Level, treatment, _results))
                continue;
            _items.RemoveAt(i);
            foreach (ItemInstance result in _results)
                _items.Insert(i++, item.MakeResult(result, Level.Random));
            i--;
            _belt.MarkItemsChanged();
            isTreated = true;
        }

        return isTreated;
    }

    internal void EjectFrom(int segment, ItemInstance stack)
    {
        var item = new BeltItem(stack, Level.Random);
        item.StopAt(_forward ? segment + 1.0f : segment);
        Eject(item);
    }

    internal void EjectAll()
    {
        foreach (BeltItem item in _items)
            Eject(item);
        _items.Clear();
    }

    internal void Load(CompoundTag tag)
    {
        _items.Clear();
        ListTag items = tag.GetList(ItemsTag, Tag.TagCompound);
        for (int i = 0; i < items.Size(); i++)
            _items.Add(BeltItem.Load(items.GetCompound(i)));
        _forward = tag.GetBoolean(ForwardTag);
    }

    internal CompoundTag Save()
    {
        var items = new ListTag();
        foreach (BeltItem item in _items)
            if (!item.Stack.IsEmpty())
                items.Add(item.Save());
        var tag = new CompoundTag();
        tag.Put(ItemsTag, items);
        tag.PutBoolean(ForwardTag, _forward);
        return tag;
    }

    private void RemoveEmpty()
    {
        bool removed = false;
        for (int i = _items.Count - 1; i >= 0; i--)
        {
            _items[i].Remember();
            if (!_items[i].Stack.IsEmpty())
                continue;
            _items.RemoveAt(i);
            removed = true;
        }

        if (removed)
            _belt.MarkItemsChanged();
    }

    private void Insert(BeltItem item)
    {
        int index = 0;
        while (index < _items.Count &&
               (_forward ? _items[index].Position >= item.Position : _items[index].Position < item.Position))
            index++;
        _items.Insert(index, item);
        _belt.MarkItemsChanged();
    }

    private void Move(ref int index, float speed, ref BeltEnd? end)
    {
        BeltItem item = _items[index];
        bool client = Level.IsClientSide;
        if (client && item.IsHeld || item.IsStalled)
            return;
        if (item.IsPinned)
        {
            item.IsPinned = false;
            return;
        }

        float distance = speed;
        bool waiting = false;
        if (index > 0)
        {
            float gap = _items[index - 1].Position - item.Position;
            waiting = Math.Abs(gap) <= Spacing;
            distance = Limit(distance, _forward ? gap - Spacing : gap + Spacing);
        }

        float left = _forward ? Length - item.Position : -item.Position;
        if (Math.Abs(left) < Math.Abs(distance) + 1.0f)
        {
            end ??= FindEnd();
            left += _forward ? -end.Value.Margin : end.Value.Margin;
        }

        float moved = Limit(distance, left);
        if (!client && _belt.Path.Slope == BeltSlope.Horizontal)
        {
            if (item.IsHeld && KeepHolding(ref index, item))
                return;
            if (!waiting && Catch(item, item.Position + moved))
                return;
        }

        if (BeltFunnels.Meet(_belt, item, item.Position + moved, _forward) || waiting || item.Stack.IsEmpty() ||
            BeltTunnels.Stops(_belt, item, item.Position + moved, _forward))
            return;
        item.Move(moved);
        if (moved != distance && !client && end.HasValue)
            Arrive(ref index, item, end.Value);
    }

    private float Limit(float distance, float limit)
    {
        return _forward ? Math.Min(distance, limit) : Math.Max(distance, limit);
    }

    private BeltEnd FindEnd()
    {
        Direction movement = _belt.MovementFacing;
        BlockPos last = _belt.GetSegmentPos(_forward ? Length - 1 : 0);
        return BeltEnd.Find(Level, last.Relative(movement), movement);
    }

    private void Arrive(ref int index, BeltItem item, BeltEnd end)
    {
        if (end.IsBlocked)
            return;
        if (end.Target == null)
        {
            Eject(item);
            _items.RemoveAt(index--);
            Leave();
            return;
        }

        Direction movement = _belt.MovementFacing;
        if (!end.Target.CanReceive(movement))
            return;
        int before = item.Stack.GetCount();
        end.Target.Receive(item, movement);
        if (item.Stack.GetCount() == before)
            return;
        if (item.Stack.IsEmpty())
            _items.RemoveAt(index--);
        Leave();
    }

    private void Leave()
    {
        BeltTunnels.Find(_belt, _forward ? Length - 1 : 0)?.Flap(_belt.MovementFacing, false);
        _belt.MarkItemsChanged();
    }

    private bool KeepHolding(ref int index, BeltItem item)
    {
        _results.Clear();
        if (FindProcessor((int)item.Position) is { } processor && processor.Hold(item.Stack, _results))
        {
            if (_results.Count > 0)
                Release(ref index, item);
            return true;
        }

        item.IsHeld = false;
        _belt.MarkItemsChanged();
        return false;
    }

    private void Release(ref int index, BeltItem item)
    {
        item.Air = null;
        item.IsHeld = false;
        _items.RemoveAt(index);
        foreach (ItemInstance result in _results)
        {
            BeltItem made = item.MakeResult(result, Level.Random);
            made.IsHeld = true;
            _items.Insert(index++, made);
        }

        if (item.Stack.IsEmpty())
        {
            index--;
        }
        else
        {
            item.PlaceAt((int)item.Position + 0.5f - (_forward ? Nudge : -Nudge));
            _items.Insert(index, item);
        }

        _belt.MarkItemsChanged();
    }

    private bool Catch(BeltItem item, float next)
    {
        if (!_forward && item.Position <= 0.5f)
            return false;
        int step = _forward ? 1 : -1;
        for (int segment = (int)(item.Position + step * 0.5f);
             _forward ? segment + 0.5f <= next : segment + 0.5f >= next;
             segment += step)
        {
            if (FindProcessor(segment) is not { } processor ||
                BeltFunnels.IsBlocked(Level, _belt.GetSegmentPos(segment).Above()) || !processor.Catch(item.Stack))
                continue;
            item.StopAt(segment + 0.5f + step * Nudge);
            item.IsHeld = true;
            _belt.MarkItemsChanged();
            return true;
        }

        return false;
    }

    private IBeltProcessor FindProcessor(int segment)
    {
        return Level.GetBlockEntity(_belt.GetSegmentPos(segment).Above(2)) as IBeltProcessor;
    }

    private void Eject(BeltItem item)
    {
        if (item.Stack.IsEmpty())
            return;
        BeltPath path = _belt.Path;
        Vec3 at = path.GetPoint(_belt.Pos, item.Position, Length);
        float speed = _belt.MoveSpeed;
        double push = speed == 0.0f ? 0.0 : Math.Sign(speed) * Math.Max(Math.Abs(speed), SlowestEject);
        var dropped = new ItemEntity(Level, at.X + path.Facing.StepX * Math.Sign(push) * Nudge, at.Y + EjectHeight,
            at.Z + path.Facing.StepZ * Math.Sign(push) * Nudge, item.Stack)
        {
            Xd = path.Facing.StepX * push,
            Yd = path.Slope.Rise * push + EjectLift,
            Zd = path.Facing.StepZ * push,
            HurtMarked = true
        };
        dropped.SetDefaultPickUpDelay();
        Level.AddEntity(dropped);
    }
}
