using System.Collections.Generic;
using Arc.Api.Networking;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Networking;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Controls;

internal sealed class SwitchedActors
{
    private const string OffTag = "DisabledActors";
    private const int CompoundTagType = 10;
    private const int None = -1;

    private readonly Contraption _contraption;
    private readonly List<ItemInstance> _off = new();
    private bool _isKnown;

    internal SwitchedActors(Contraption contraption)
    {
        _contraption = contraption;
    }

    internal bool IsOff(ItemInstance kind) => Find(ItemInstance.Empty) != None || Find(kind) != None;

    internal void Start()
    {
        if (!_isKnown)
            foreach (ActorContext actor in _contraption.Actors)
                if (actor.Behaviour is ControlsActor && _contraption.Controls.IsOffAtStart(actor))
                    Add(ControlsActor.GetFilter(actor));
        _isKnown = true;
        Apply();
    }

    internal bool Toggle(ItemInstance filter)
    {
        bool wereAllOff = Remove(ItemInstance.Empty);
        bool turnsOn;
        if (filter.IsEmpty())
        {
            _off.Clear();
            turnsOn = wereAllOff;
        }
        else
        {
            turnsOn = Remove(filter) || wereAllOff;
            if (wereAllOff)
                AddAllExcept(filter);
        }

        if (!turnsOn)
            Add(filter);
        Apply();
        ContraptionPackets.SendSwitches(_contraption.Entity);
        return turnsOn;
    }

    internal void Follow(ItemInstance filter, bool isOn)
    {
        if (isOn)
            Remove(filter);
        else
            Add(filter);
        Apply();
        ContraptionPackets.SendSwitches(_contraption.Entity);
    }

    internal void Save(CompoundTag tag)
    {
        if (!_isKnown)
            return;
        var kinds = new ListTag();
        foreach (ItemInstance kind in _off)
            kinds.Add(kind.IsEmpty() ? new CompoundTag() : kind.Save(new CompoundTag()));
        tag.Put(OffTag, kinds);
    }

    internal void Load(CompoundTag tag)
    {
        _isKnown = tag.Contains(OffTag);
        _off.Clear();
        ListTag kinds = tag.GetList(OffTag, CompoundTagType);
        for (int i = 0; i < kinds.Size(); i++)
        {
            CompoundTag kind = kinds.GetCompound(i);
            _off.Add(kind.IsEmpty() ? ItemInstance.Empty : new ItemInstance(kind));
        }
    }

    internal void Write(PacketByteBuf buf)
    {
        buf.WriteVarInt(_off.Count);
        foreach (ItemInstance kind in _off)
            buf.WriteItemStack(kind);
    }

    internal void Read(PacketByteBuf buf)
    {
        _isKnown = true;
        _off.Clear();
        int count = buf.ReadVarInt();
        for (int i = 0; i < count; i++)
            _off.Add(buf.ReadItemStack());
        Apply();
    }

    private static ItemInstance KindOf(ActorContext actor) => new(actor.State.GetBlock());

    private static bool AreAlike(ItemInstance first, ItemInstance second)
    {
        return first.IsEmpty() ? second.IsEmpty() : first.SameItem(second) && ItemInstance.TagMatches(first, second);
    }

    private int Find(ItemInstance kind)
    {
        for (int i = 0; i < _off.Count; i++)
            if (AreAlike(_off[i], kind))
                return i;
        return None;
    }

    private void Add(ItemInstance kind)
    {
        if (Find(kind) == None)
            _off.Add(kind);
    }

    private bool Remove(ItemInstance kind)
    {
        int index = Find(kind);
        if (index == None)
            return false;
        _off.RemoveAt(index);
        return true;
    }

    private void AddAllExcept(ItemInstance filter)
    {
        foreach (ActorContext actor in _contraption.Actors)
            if (actor.Behaviour.CanBeSwitched && KindOf(actor) is var kind && !AreAlike(kind, filter))
                Add(kind);
    }

    private void Apply()
    {
        foreach (ActorContext actor in _contraption.Actors)
        {
            if (!actor.Behaviour.CanBeSwitched)
                continue;
            bool wasDisabled = actor.IsDisabled;
            actor.IsDisabled = IsOff(KindOf(actor));
            if (actor.IsDisabled && !wasDisabled && actor.Level != null)
                actor.Behaviour.SwitchOff(actor);
        }
    }
}
