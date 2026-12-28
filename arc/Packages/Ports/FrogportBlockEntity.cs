using System;
using Arc.Api.BlockEntities;
using Arc.Api.Transfer;
using ArcCreate.Advancements;
using ArcCreate.ChainConveyors;
using ArcCreate.ChainConveyors.Packages;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Logistics;
using ArcCreate.Packages.Packagers;
using ArcCreate.Ponder.Levels;
using ArcCreate.Worlds;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Packages.Ports;

public sealed class FrogportBlockEntity : PortBlockEntity, IChainPort
{
    private const string YawTag = "PlacedYaw";
    private const string ExpectingTag = "Anticipate";
    private const float ExpectingPace = 0.1f;
    private const float OpeningPace = 0.35f;
    private const double Lean = 180.0;

    private readonly Chase _expecting = new(ExpectingPace);
    private readonly Chase _opening = new(OpeningPace);
    private readonly Predicate<ItemInstance> _isAnyBox = PackageItem.IsPackage;
    private readonly Predicate<ItemInstance> _isForOthers;
    private bool _isExpecting;

    public FrogportBlockEntity()
    {
        Tongue = new FrogTongue(this);
        _isForOthers = box => PackageItem.IsPackage(box) && !Collects(box);
    }

    internal FrogTongue Tongue { get; }
    internal float PlacedYaw { get; set; }

    internal float Yaw
    {
        get
        {
            if (Target?.FindPoint(this) is not { } point)
                return PlacedYaw;
            Vector3d way = point - Vector3d.CentreOf(Pos);
            return LoopAngle.Of(way.X, way.Z) + (float)Lean;
        }
    }

    public override ulong GetType() => CreatePorts.FrogportType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new FrogportBlockEntity();
        Clone(copy);
        return copy;
    }

    public bool Catch(ItemInstance box)
    {
        if (Tongue.IsBusy || !Contents.HasEmptySlot)
            return false;
        Tongue.Start(box, false);
        LogisticsAdvancements.Frogport.AwardTo(this);
        return true;
    }

    public void Expect()
    {
        if (_isExpecting || Tongue.IsBusy || !Contents.HasEmptySlot)
            return;
        _isExpecting = true;
        this.Sync();
    }

    internal float GetExpecting(float partialTicks) => _expecting.Get(partialTicks);

    internal float GetOpening(float partialTicks) => _opening.Get(partialTicks);

    internal void Send(ItemInstance box)
    {
        if (Target?.Send(this, box) != true)
            Drop(box);
    }

    internal void Swallow(ItemInstance box)
    {
        if (!ItemStorages.Insert(Contents.Storage, box, false, out _))
            Drop(box);
    }

    internal void Collect()
    {
        if (Tongue.IsBusy || Target?.CanSend(this) != true)
            return;
        ItemInstance box = ItemStorages.Take(Contents.Storage, 1, false, _isForOthers);
        if (box.IsEmpty() && FindStorageBelow() is { } below)
            box = ItemStorages.Take(below, 1, false,
                Level.GetBlockEntity(Pos.Below()) is PackagerBlockEntity ? _isAnyBox : _isForOthers);
        if (!box.IsEmpty())
            Tongue.Start(box, true);
    }

    internal override void Dismantle()
    {
        base.Dismantle();
        Drop(Tongue.TakeBox());
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        LoadPose(tag);
    }

    public override CompoundTag Save(CompoundTag tag) => SavePose(base.Save(tag));

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        LoadPose(tag);
        _isExpecting |= tag.GetBoolean(ExpectingTag);
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        tag.PutBoolean(ExpectingTag, _isExpecting);
        return ClientTag.Fit(SavePose(base.ToClientTag(tag)));
    }

    protected override void Check()
    {
        if (Tongue.IsBusy || Level is SceneLevel)
            return;
        Deliver();
        Collect();
    }

    protected override void TickServer()
    {
        if (Tongue.Tick(false))
            _isExpecting = false;
        TickExpecting();
    }

    protected override void TickClient()
    {
        if (Tongue.Tick(true))
        {
            _isExpecting = false;
            _expecting.Reset();
        }

        TickExpecting();
        bool wasOpen = _opening.Value > 0.0f;
        _opening.Tick(OpenCount > 0 ? 1.0f : 0.0f);
        if (wasOpen && _opening.Value == 0.0f)
            FrogportEffects.PlayClose(this);
    }

    private void TickExpecting()
    {
        if (!_isExpecting)
            return;
        if (_expecting.Value >= 1.0f)
        {
            _isExpecting = false;
            _expecting.Reset();
            return;
        }

        _expecting.Tick(1.0f);
    }

    private void Deliver()
    {
        if (Contents.IsEmpty() || FindStorageBelow() is not { } below)
            return;
        for (uint slot = 0; slot < PortInventory.Slots; slot++)
        {
            ItemInstance box = Contents.GetItem(slot);
            if (!box.IsEmpty() && Collects(box) && ItemStorages.Insert(below, box, false, out _))
                Contents.SetItem(slot, ItemInstance.Empty);
        }
    }

    private IStorage<ItemVariant> FindStorageBelow()
    {
        BlockPos below = Pos.Below();
        return Level.GetBlockEntity(below) is null or FrogportBlockEntity
            ? null
            : ItemStorage.Sided.Find(Level, below, Direction.UP);
    }

    private void LoadPose(CompoundTag tag)
    {
        PlacedYaw = tag.GetFloat(YawTag);
        Tongue.Load(tag);
    }

    private CompoundTag SavePose(CompoundTag tag)
    {
        tag.PutFloat(YawTag, PlacedYaw);
        Tongue.Save(tag);
        return tag;
    }
}
