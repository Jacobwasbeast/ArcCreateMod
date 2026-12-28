using System.Collections.Generic;
using Arc.Api.BlockEntities;
using Arc.Api.Transfer;
using Arc.Api.Util;
using ArcCreate.Advancements;
using ArcCreate.Packages.Orders;
using ArcCreate.Packages.Ports;
using ArcCreate.Stock.Links;
using ArcCreate.Stock.Networks;
using ArcCreate.Worlds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;

namespace ArcCreate.Packages.Packagers;

public class PackagerBlockEntity : BlockEntity, IBlockEntityClientSerializable, ITickable
{
    private const string PoweredTag = "Active";
    private const string InwardTag = "AnimationInward";
    private const string TicksTag = "AnimationTicks";
    private const string AddressTag = "SignAddress";
    private const string BoxTag = "HeldBox";
    private const string UnpackedTag = "InsertedBox";
    private const string QueueTag = "QueuedExitingPackages";
    private const string SummaryTag = "LastSummary";
    private const int Cycle = 20;
    private const int Late = 5;
    private const int CheckInterval = 10;
    private const int PulseCooldown = 40;
    private const int MostPackages = 100;
    private const float OpenVolume = 0.5f;
    private const float OpenPitch = 0.75f;
    private const float CloseVolume = 0.25f;
    private const float ClosePitch = 0.75f;
    private const float SoundRange = 16.0f;

    private readonly PackagerFixtures _fixtures;
    private readonly List<CountedItem> _queue = new();
    private ItemInstance _unpacked = ItemInstance.Empty;
    private ItemSummary _summary;
    private string _address = "";
    private int _ticks;
    private int _cooldown;
    private int _untilCheck;
    private bool _isInward = true;
    private bool _isPowered;

    public PackagerBlockEntity()
    {
        Slot = new PackagerSlot(this);
        Target = new PackagerTarget(this);
        _fixtures = new PackagerFixtures(this);
    }

    internal PackagerSlot Slot { get; }
    internal PackagerTarget Target { get; }
    internal ItemInstance Box { get; private set; } = ItemInstance.Empty;
    internal Direction Facing => PackagerBlock.FacingOf(Level.GetBlockState(Pos));
    internal bool IsMoving => _ticks > 0;
    internal bool CanTakeBox => !IsMoving && !Box.IsEmpty();
    internal bool IsOccupied => IsMoving || !Box.IsEmpty();
    internal bool HasQueue => _queue.Count > 0;
    internal bool IsCoolingDown => _cooldown > 0;
    internal virtual bool ServesStock => true;

    private bool ObeysSignal => !PackagerBlock.IsLinked(Level.GetBlockState(Pos));

    internal bool IsHatchOpen => _ticks > (_isInward ? 1 : Late) && _ticks < Cycle - (_isInward ? Late : 1);

    internal ItemInstance ShownBox
    {
        get
        {
            if (_isInward)
                return _ticks <= Cycle / 2 ? ItemInstance.Empty : _unpacked;
            return _ticks >= Cycle / 2 ? ItemInstance.Empty : Box;
        }
    }

    public override ulong GetType() => CreatePackages.PackagerType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new PackagerBlockEntity();
        Clone(copy);
        return copy;
    }

    internal float GetTrayOffset(float partialTicks)
    {
        float ticks = _ticks - partialTicks - (_isInward ? 0 : Late);
        float progress = Mth.Clamp(ticks / (Cycle - Late) * 2.0f - 1.0f, -1.0f, 1.0f);
        progress = 1.0f - progress * progress;
        return progress * progress;
    }

    internal void Show(ItemInstance box, bool isInward)
    {
        if (isInward)
            _unpacked = box;
        else
            Box = box;
        _isInward = isInward;
        _ticks = Cycle;
    }

    internal void HideBox() => Box = ItemInstance.Empty;

    internal ItemInstance TakeBox()
    {
        ItemInstance box = Box;
        Box = ItemInstance.Empty;
        MarkChanged();
        return box;
    }

    internal void ReturnBox(ItemInstance box)
    {
        Box = box;
        MarkChanged();
    }

    internal bool CanReceive(ItemInstance box)
    {
        return PackageItem.IsPackage(box) && Box.IsEmpty() && _queue.Count == 0 && !IsMoving && Unpack(box, true);
    }

    internal void Receive(ItemInstance box)
    {
        if (!Unpack(box, false))
            return;
        CountItems();
        if (PackageContents.HasAny(box))
            Move(box, true);
    }

    internal ItemSummary CountItems()
    {
        IStorage<ItemVariant> storage = Target.FindStorage();
        if (_summary != null && Target.IsUnchanged(storage))
            return _summary;
        ItemSummary counted = Target.Count(storage);
        Target.Remember(storage);
        if (_summary != null)
            _fixtures.Announce(_summary, counted);
        _summary = counted;
        return counted;
    }

    internal bool IsTooBusy(int longestQueue) => _queue.Count >= longestQueue;

    internal void Fulfil(List<PackagingRequest> requests)
    {
        StockLinkBlockEntity link = _fixtures.FindLink();
        link?.Flash();
        IStorage<ItemVariant> storage = Target.FindStorage();
        for (int i = 0; i < MostPackages && requests.Count > 0 && storage != null; i++)
        {
            var packing = new Packing(storage);
            ItemInstance box = packing.Pack(requests, Level.Random);
            if (box.IsEmpty())
                continue;
            if (link != null)
                StockSummaries.Take(link.Network, packing.Load.Stacks);
            Release(box);
        }

        CountItems();
        MarkChanged();
    }

    internal void Activate()
    {
        _isPowered = true;
        SetChanged();
        UpdateLinked();
        if (!ObeysSignal)
            return;
        SendOnSignal();
        if (_cooldown <= 0)
            _cooldown = PulseCooldown;
    }

    internal void DropContents()
    {
        if (!Box.IsEmpty())
            Block.PopResource(Level, Pos, Box);
        Box = ItemInstance.Empty;
        foreach (CountedItem entry in _queue)
            for (int i = 0; i < entry.Count; i++)
                Block.PopResource(Level, Pos, entry.Stack.Copy());
        _queue.Clear();
    }

    public override void Tick()
    {
        if (Level.GetBlockState(Pos).GetBlock() is not PackagerBlock)
            return;
        if (_cooldown > 0)
            _cooldown--;
        if (Level.IsClientSide)
        {
            Animate();
            return;
        }

        if (_ticks > 0)
        {
            if (--_ticks == 0)
                FinishMoving();
        }
        else if (_queue.Count > 0 && Box.IsEmpty())
        {
            SendNext();
        }

        if (_untilCheck-- > 0)
            return;
        _untilCheck = CheckInterval;
        Check();
    }

    public void FromClientTag(CompoundTag tag) => LoadShown(tag);

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        SaveShown(tag);
        return ClientTag.Fit(tag);
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        LoadShown(tag);
        _isPowered = tag.GetBoolean(PoweredTag);
        _address = tag.GetString(AddressTag);
        _queue.Clear();
        _queue.AddRange(CountedItem.LoadAll(tag, QueueTag));
        if (!tag.Contains(SummaryTag))
            return;
        _summary = new ItemSummary();
        foreach (CountedItem item in CountedItem.LoadAll(tag, SummaryTag))
            _summary.Add(item.Stack, item.Count);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        SaveShown(tag);
        tag.PutBoolean(PoweredTag, _isPowered);
        tag.PutString(AddressTag, _address);
        if (_queue.Count > 0)
            tag.Put(QueueTag, CountedItem.SaveAll(_queue));
        if (_summary != null)
            tag.Put(SummaryTag, CountedItem.SaveAll(_summary.All));
        return tag;
    }

    internal virtual void SendOnSignal()
    {
        if (IsOccupied || IsCoolingDown || Target.FindStorage() is not { } storage)
            return;
        ReadSigns();
        ItemInstance box = new Packing(storage).PackAnything(_address, Level.Random);
        if (box.IsEmpty())
            return;
        Release(box);
        CountItems();
    }

    protected virtual bool Unpack(ItemInstance box, bool simulate) => Target.Unpack(box, simulate);

    protected string ReadSigns() => _address = SignAddress.Find(Level, Pos);

    protected void Release(ItemInstance box)
    {
        if (IsOccupied)
        {
            Queue(new CountedItem(box, 1));
            return;
        }

        Box = box;
        LogisticsAdvancements.Packager.AwardTo(this);
        Move(ItemInstance.Empty, false);
    }

    private protected void Queue(CountedItem boxes)
    {
        _queue.Add(boxes);
        MarkChanged();
    }

    private void Check()
    {
        UpdateLinked();
        if (_fixtures.HasPromises())
            CountItems();
        if (!_isPowered)
            return;
        _isPowered = PackagerBlock.IsPowered(Level.GetBlockState(Pos));
        if (ObeysSignal)
            SendOnSignal();
    }

    private void UpdateLinked()
    {
        if (ServesStock)
            PackagerBlock.SetLinked(Level, Pos, _fixtures.FindLink() != null);
    }

    private void SendNext()
    {
        CountedItem next = _queue[0];
        Box = next.Stack.Copy();
        if (--next.Count <= 0)
            _queue.RemoveAt(0);
        Move(ItemInstance.Empty, false);
    }

    private void Move(ItemInstance unpacked, bool isInward)
    {
        _unpacked = unpacked;
        _isInward = isInward;
        _ticks = Cycle;
        MarkChanged();
    }

    private void FinishMoving()
    {
        _unpacked = ItemInstance.Empty;
        Level.UpdateNeighbourForOutputSignal(Pos, Level.GetBlockState(Pos).GetBlock());
        SetChanged();
        if (!_isInward && Level.GetBlockEntity(Pos.Above()) is FrogportBlockEntity frogport)
            frogport.Collect();
    }

    private void Animate()
    {
        if (_ticks == 0)
            return;
        if (_ticks == Cycle - (_isInward ? Late : 1))
            PlaySound(SoundEvents.ShulkerOpen, OpenVolume, OpenPitch);
        if (_ticks == (_isInward ? 1 : Late))
            PlaySound(SoundEvents.IronTrapdoorClose, CloseVolume, ClosePitch);
        _ticks--;
    }

    private void PlaySound(SoundEvent sound, float volume, float pitch)
    {
        Level.PlayLocalSound(Pos.X + 0.5, Pos.Y + 0.5, Pos.Z + 0.5, sound, SoundSource.Blocks, volume, pitch, true,
            SoundRange);
    }

    private void MarkChanged()
    {
        SetChanged();
        Level.UpdateNeighbourForOutputSignal(Pos, Level.GetBlockState(Pos).GetBlock());
        this.Sync();
    }

    private void LoadShown(CompoundTag tag)
    {
        Box = LoadBox(tag, BoxTag);
        _unpacked = LoadBox(tag, UnpackedTag);
        _isInward = tag.GetBoolean(InwardTag);
        _ticks = tag.GetInt(TicksTag);
    }

    private void SaveShown(CompoundTag tag)
    {
        SaveBox(tag, BoxTag, Box);
        SaveBox(tag, UnpackedTag, _unpacked);
        tag.PutBoolean(InwardTag, _isInward);
        tag.PutInt(TicksTag, _ticks);
    }

    private static ItemInstance LoadBox(CompoundTag tag, string name)
    {
        return tag.Contains(name) ? new ItemInstance(tag.GetCompound(name)) : ItemInstance.Empty;
    }

    private static void SaveBox(CompoundTag tag, string name, ItemInstance box)
    {
        if (!box.IsEmpty())
            tag.Put(name, box.Save(new CompoundTag()));
    }
}
