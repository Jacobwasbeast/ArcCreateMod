using System.Collections.Generic;
using Arc.Api.Util;
using ArcCreate.Packages.Orders;
using ArcCreate.Packages.Packagers;
using ArcCreate.Redstone.Links;
using ArcCreate.Stock.Networks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Nbt;

namespace ArcCreate.Stock.Links;

public sealed class StockLinkBlockEntity : StockNodeBlockEntity, ITickable, IPackagerFixture
{
    private const string PowerTag = "Power";
    private const string OwnerTag = "PlacedBy";
    private const int FullPower = 15;
    private const float SignalVolume = 0.75f;
    private const float SignalPitch = 1.25f;
    private const float WallRise = 0.25f;
    private const float ForwardShift = 0.125f;

    private string _owner = "";
    private bool _isKnown;

    internal LinkGlow Glow { get; } = new();
    internal int Power { get; private set; }

    public override ulong GetType() => CreateStock.LinkType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new StockLinkBlockEntity { Power = Power, _owner = _owner };
        CopyTo(copy);
        return copy;
    }

    bool IPackagerFixture.IsOn(BlockPos packager) => IsOn(packager);

    internal bool IsOn(BlockPos packager)
    {
        BlockState state = Level.GetBlockState(Pos);
        return state.GetBlock() is StockLinkBlock &&
               Pos.Relative(StockLinkBlock.OutwardOf(state).GetOpposite()) == packager;
    }

    void IPackagerFixture.CollectPromises(ICollection<PromiseQueue> queues)
    {
        if (StockNetworks.Find(Network) is { Promises: { IsEmpty: false } promises } && !queues.Contains(promises))
            queues.Add(promises);
    }

    internal PackagerBlockEntity FindPackager()
    {
        BlockState state = Level.GetBlockState(Pos);
        if (Power == FullPower || state.GetBlock() is not StockLinkBlock)
            return null;
        BlockPos pos = Pos.Relative(StockLinkBlock.OutwardOf(state).GetOpposite());
        return Level.HasChunkAt(pos) && Level.GetBlockEntity(pos) is PackagerBlockEntity { ServesStock: true } packager
            ? packager
            : null;
    }

    internal ItemSummary CountItems(InventoryPlace? ignored)
    {
        return FindPackager() is { } packager && !IsIgnored(packager, ignored)
            ? packager.CountItems()
            : ItemSummary.Empty;
    }

    internal static bool IsIgnored(PackagerBlockEntity packager, InventoryPlace? ignored)
    {
        return ignored is { } place && packager.Target.FindPlace() is { } own && own.Overlaps(place);
    }

    internal void SetOwner(Player player)
    {
        _owner = player.GetUUID();
        MarkChanged();
    }

    internal void SetPower(int power)
    {
        if (power == Power)
            return;
        Power = power;
        MarkChanged();
    }

    internal void Flash() => Level.BlockEvent(Pos, Level.GetBlockState(Pos).GetBlock(), StockSignal.SentEvent, 0);

    internal void Forget()
    {
        if (_isKnown)
            PresentLinks.Remove(Network, this);
        _isKnown = false;
    }

    internal void Dismantle()
    {
        Forget();
        StockNetworks.Remove(Network, LinkPlace.Of(this));
    }

    public override void Tick()
    {
        if (Level.IsClientSide)
        {
            Glow.Tick();
            return;
        }

        if (_isKnown)
            return;
        _isKnown = true;
        PresentLinks.Add(Network, this);
        StockNetworks.Add(Network, LinkPlace.Of(this), _owner);
        BlockState state = Level.GetBlockState(Pos);
        if (state.GetBlock() is StockLinkBlock)
            SetPower(StockLinkBlock.GetPower(Level, Pos, state));
    }

    public override void SetRemoved()
    {
        base.SetRemoved();
        if (Level is { IsClientSide: false })
            Forget();
    }

    public override bool TriggerEvent(int id, int param)
    {
        if (id != StockSignal.SentEvent)
            return base.TriggerEvent(id, param);
        if (!Level.IsClientSide)
            return true;
        BlockState state = Level.GetBlockState(Pos);
        if (state.GetBlock() is not StockLinkBlock)
            return true;
        AttachFace face = StockLinkBlock.FaceOf(state);
        Direction facing = StockLinkBlock.FacingOf(state);
        float shift = face == GrindstoneBlock.Floor ? ForwardShift : -ForwardShift;
        Glow.Flash();
        StockSignal.Show(Level, Pos.X + 0.5 + facing.StepX * shift,
            Pos.Y + 0.5 + (face == GrindstoneBlock.Wall ? WallRise : 0.0), Pos.Z + 0.5 + facing.StepZ * shift,
            face != GrindstoneBlock.Ceiling, SignalVolume, SignalPitch);
        return true;
    }

    protected override void Read(CompoundTag tag)
    {
        base.Read(tag);
        Power = tag.GetInt(PowerTag);
        _owner = tag.GetString(OwnerTag);
    }

    protected override void Write(CompoundTag tag)
    {
        base.Write(tag);
        tag.PutInt(PowerTag, Power);
        tag.PutString(OwnerTag, _owner);
    }
}
