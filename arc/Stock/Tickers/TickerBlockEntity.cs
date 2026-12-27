using System.Collections.Generic;
using Arc.Api.Transfer;
using ArcCreate.Logistics.Filters;
using ArcCreate.Packages.Orders;
using ArcCreate.Stock.Networks;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;
using ConsolesForever.Util;

namespace ArcCreate.Stock.Tickers;

public sealed class TickerBlockEntity : StockNodeBlockEntity
{
    internal const int MostCategories = 32;
    private const string AddressTag = "PreviousAddress";
    private const string PaymentsTag = "ReceivedPayments";
    private const string CategoriesTag = "Categories";
    private const string HiddenTag = "HiddenCategories";
    private const string PlayerTag = "Id";
    private const string IndicesTag = "Indices";
    private const int CompoundTagType = 10;
    private const float PickupVolume = 0.2f;
    private const float PickupPitch = 1.0f;

    private readonly Dictionary<string, int[]> _hidden = new();
    private readonly List<ItemInstance> _categories = new();
    private readonly PaymentBox _payments;

    public TickerBlockEntity()
    {
        _payments = new PaymentBox(MarkPaid);
        Storage = InventoryStorage.Of(_payments);
    }

    internal IStorage<ItemVariant> Storage { get; }
    internal IContainer Payments => _payments;
    internal IReadOnlyList<ItemInstance> Categories => _categories;
    internal string Address { get; private set; } = "";

    public override ulong GetType() => CreateStock.TickerType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new TickerBlockEntity { Address = Address };
        CopyTo(copy);
        return copy;
    }

    internal int[] GetHidden(Player player) => _hidden.GetValueOrDefault(player.GetUUID());

    internal void Hide(Player player, int[] categories)
    {
        if (categories.Length == 0)
            _hidden.Remove(player.GetUUID());
        else
            _hidden[player.GetUUID()] = categories;
        MarkChanged();
    }

    internal bool Order(PackageOrder order, string address)
    {
        bool isSent = StockRequest.Send(Network, QueueLimits.Player, order, null, address);
        if (isSent)
            StockSummaries.Renew(Network);
        if (address == Address)
            return isSent;
        Address = address;
        MarkChanged();
        return isSent;
    }

    internal void Announce() => Level.BlockEvent(Pos, Level.GetBlockState(Pos).GetBlock(), StockSignal.SentEvent, 0);

    public override bool TriggerEvent(int id, int param)
    {
        if (id != StockSignal.SentEvent)
            return base.TriggerEvent(id, param);
        if (Level.IsClientSide)
            StockSignal.Show(Level, Pos.X + 0.5, Pos.Y + 0.5, Pos.Z + 0.5, true, 1.0f, 1.0f);
        return true;
    }

    internal bool HandOverPayments(Player player)
    {
        if (_payments.IsEmpty())
            return false;
        for (uint slot = 0; slot < PaymentBox.Slots; slot++)
        {
            ItemInstance paid = _payments.RemoveItemNoUpdate((int)slot);
            if (!paid.IsEmpty())
                player.Inventory.PlaceItemBackInInventory(Level, paid);
        }

        _payments.SetChanged();
        StockSounds.Play(Level, Pos, SoundEvents.ItemPickup, PickupVolume, PickupPitch);
        return true;
    }

    internal void PutCategory(Player player, int index, int slot)
    {
        ItemInstance held = player.Inventory.GetItem((uint)slot);
        if (held.GetItem() is not FilterItem || index < 0 || index > _categories.Count || index >= MostCategories)
            return;
        ItemInstance filter = held.Copy();
        filter.SetCount(1);
        held.Shrink(1);
        if (index == _categories.Count)
        {
            _categories.Add(filter);
        }
        else
        {
            player.Inventory.PlaceItemBackInInventory(Level, _categories[index]);
            _categories[index] = filter;
        }

        MarkChanged();
    }

    internal void MoveCategory(int from, int to)
    {
        if (!HasCategory(from) || !HasCategory(to))
            return;
        ItemInstance moved = _categories[from];
        _categories.RemoveAt(from);
        _categories.Insert(to, moved);
        MarkChanged();
    }

    internal void RenameCategory(int index, string name)
    {
        if (!HasCategory(index))
            return;
        if (string.IsNullOrWhiteSpace(name))
            _categories[index].ResetHoverName();
        else
            _categories[index].SetHoverName(name);
        MarkChanged();
    }

    internal void RemoveCategory(Player player, int index)
    {
        if (!HasCategory(index))
            return;
        player.Inventory.PlaceItemBackInInventory(Level, _categories[index]);
        _categories.RemoveAt(index);
        MarkChanged();
    }

    internal void DropContents()
    {
        for (uint slot = 0; slot < PaymentBox.Slots; slot++)
            Drop(_payments.GetItem(slot));
        foreach (ItemInstance filter in _categories)
            Drop(filter);
        _categories.Clear();
    }

    protected override void Read(CompoundTag tag)
    {
        base.Read(tag);
        Address = tag.GetString(AddressTag);
        _payments.Items = NonNullList<ItemInstance>.WithSize(PaymentBox.Slots, ItemInstance.Empty);
        ContainerHelper.LoadAllItems(tag.GetCompound(PaymentsTag), _payments.Items);
        _categories.Clear();
        ListTag categories = tag.GetList(CategoriesTag, CompoundTagType);
        for (int i = 0; i < categories.Size(); i++)
            _categories.Add(new ItemInstance(categories.GetCompound(i)));
        _hidden.Clear();
        ListTag hidden = tag.GetList(HiddenTag, CompoundTagType);
        for (int i = 0; i < hidden.Size(); i++)
        {
            CompoundTag entry = hidden.GetCompound(i);
            _hidden[entry.GetString(PlayerTag)] = entry.GetIntArray(IndicesTag);
        }
    }

    protected override void Write(CompoundTag tag)
    {
        base.Write(tag);
        tag.PutString(AddressTag, Address);
        tag.Put(PaymentsTag, ContainerHelper.SaveAllItems(new CompoundTag(), _payments.Items));
        var categories = new ListTag();
        foreach (ItemInstance filter in _categories)
            categories.Add(filter.Save(new CompoundTag()));
        tag.Put(CategoriesTag, categories);
        var hidden = new ListTag();
        foreach ((string player, int[] indices) in _hidden)
        {
            var entry = new CompoundTag();
            entry.PutString(PlayerTag, player);
            entry.PutIntArray(IndicesTag, indices);
            hidden.Add(entry);
        }

        tag.Put(HiddenTag, hidden);
    }

    private bool HasCategory(int index) => index >= 0 && index < _categories.Count;

    private void MarkPaid()
    {
        if (Level != null)
            MarkChanged();
    }

    private void Drop(ItemInstance stack)
    {
        if (!stack.IsEmpty())
            Block.PopResource(Level, Pos, stack);
    }
}
