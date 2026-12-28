using System;
using ArcCreate.Packages.Orders;
using ArcCreate.Stock.Networks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Stock.Requesters;

public sealed class RequesterBlockEntity : StockNodeBlockEntity
{
    private const string PoweredTag = "Powered";
    private const string SuccessTag = "Success";
    private const string PartialTag = "AllowPartial";
    private const string OrderTag = "EncodedRequest";
    private const string AddressTag = "EncodedAddress";
    private const float ConfirmPitch = 1.5f;
    private const float AnswerVolume = 0.5f;

    private bool _isPowered;

    internal PackageOrder Order { get; private set; } = PackageOrder.Empty;
    internal string Address { get; private set; } = "";
    internal bool AllowsPartial { get; private set; }
    internal bool HasSucceeded { get; private set; }

    public override ulong GetType() => CreateStock.RequesterType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new RequesterBlockEntity
        {
            Order = Order, Address = Address, AllowsPartial = AllowsPartial, HasSucceeded = HasSucceeded,
            _isPowered = _isPowered
        };
        CopyTo(copy);
        return copy;
    }

    internal void Configure(ProgrammedOrder programmed)
    {
        Configure(programmed.Order, programmed.Address, AllowsPartial);
    }

    internal void Configure(PackageOrder order, string address, bool allowsPartial)
    {
        Order = order;
        Address = address;
        AllowsPartial = allowsPartial;
        MarkChanged();
    }

    internal void TakeSignal(bool isPowered)
    {
        if (_isPowered == isPowered)
            return;
        _isPowered = isPowered;
        HasSucceeded = isPowered && !Order.IsEmpty && Request();
        MarkChanged();
        Level.UpdateNeighbourForOutputSignal(Pos, Level.GetBlockState(Pos).GetBlock());
    }

    public override bool TriggerEvent(int id, int param)
    {
        if (id is not (StockSignal.SentEvent or StockSignal.RefusedEvent))
            return base.TriggerEvent(id, param);
        if (!Level.IsClientSide)
            return true;
        double x = Pos.X + 0.5;
        double y = Pos.Y + 0.5;
        double z = Pos.Z + 0.5;
        if (id == StockSignal.SentEvent)
            StockSignal.Show(Level, x, y, z, true, 1.0f, 1.0f);
        else
            Level.AddParticle(ParticleType.ParticleMagicCrit, x, y + 1.0, z, 0.0, 0.0, 0.0, Array.Empty<int>());
        return true;
    }

    protected override void Read(CompoundTag tag)
    {
        base.Read(tag);
        _isPowered = tag.GetBoolean(PoweredTag);
        HasSucceeded = tag.GetBoolean(SuccessTag);
        AllowsPartial = tag.GetBoolean(PartialTag);
        Order = PackageOrder.Load(tag.GetCompound(OrderTag));
        Address = tag.GetString(AddressTag);
    }

    protected override void Write(CompoundTag tag)
    {
        base.Write(tag);
        tag.PutBoolean(PoweredTag, _isPowered);
        tag.PutBoolean(SuccessTag, HasSucceeded);
        tag.PutBoolean(PartialTag, AllowsPartial);
        tag.Put(OrderTag, Order.Save());
        tag.PutString(AddressTag, Address);
    }

    private bool Request()
    {
        bool hasAny = FindStock(out bool hasAll);
        if (!hasAll && !AllowsPartial)
        {
            Answer(false);
            return false;
        }

        StockRequest.Send(Network, QueueLimits.Redstone, Order, null, Address);
        Answer(hasAny);
        return true;
    }

    private bool FindStock(out bool hasAll)
    {
        ItemSummary stock = StockSummaries.GetExact(Network);
        var wanted = new ItemSummary();
        foreach (CountedItem item in Order.Stacks)
            wanted.Add(item.Stack, item.Count);
        bool hasAny = false;
        hasAll = true;
        foreach (CountedItem item in wanted.All)
        {
            if (stock.CountOf(item.Stack) >= item.Count)
                hasAny = true;
            else
                hasAll = false;
        }

        return hasAny;
    }

    private void Answer(bool isSent)
    {
        if (isSent)
            StockSounds.Confirm(Level, Pos, AnswerVolume, ConfirmPitch);
        else
            StockSounds.Deny(Level, Pos, AnswerVolume);
        Level.BlockEvent(Pos, Level.GetBlockState(Pos).GetBlock(),
            isSent ? StockSignal.SentEvent : StockSignal.RefusedEvent, 0);
    }
}
