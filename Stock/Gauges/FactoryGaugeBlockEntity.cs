using System.Collections.Generic;
using System.Numerics;
using Arc.Api.BlockEntities;
using Arc.Api.Util;
using ArcCreate.Contraptions;
using ArcCreate.Decoration;
using ArcCreate.Packages.Packagers;
using ArcCreate.Stock.Networks;
using ArcCreate.Worlds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;

namespace ArcCreate.Stock.Gauges;

public sealed class FactoryGaugeBlockEntity : BlockEntity, ITickable, IBlockEntityClientSerializable, IStockNode,
    IPackagerFixture, IMovedBlockEntity
{
    private const string RestockerTag = "Restocker";
    private const int CheckInterval = 10;
    private const int ResendDelay = 3;
    private const double ViewDistance = 64.0;
    private const float QuietPitch = 0.8f;

    private readonly GaugePanel[] _panels = new GaugePanel[GaugeSlots.Count];
    private int _age;
    private int _untilResend;

    internal bool IsRestocker { get; private set; }

    internal int Filled
    {
        get
        {
            int filled = 0;
            for (int slot = 0; slot < _panels.Length; slot++)
                if (_panels[slot] != null)
                    filled |= 1 << slot;
            return filled;
        }
    }

    internal int PanelCount => BitOperations.PopCount((uint)Filled);

    public override ulong GetType() => CreateGauges.GaugeType.GetGameType();

    public override double GetViewDistance() => ViewDistance * ViewDistance;

    public override BlockEntity Clone()
    {
        var copy = new FactoryGaugeBlockEntity();
        copy.Read(Write(new CompoundTag(), false));
        Clone(copy);
        return copy;
    }

    long? IStockNode.FindNetwork(float hitX, float hitY, float hitZ)
    {
        return _panels[FindSlot(hitX, hitY, hitZ)] is { } panel && !panel.Item.IsEmpty() ? panel.Network : null;
    }

    void IStockNode.AddOutlines(long network, List<AABB> boxes)
    {
        GaugeFrame frame = GaugeFrame.Of(Level.GetBlockState(Pos));
        foreach (GaugePanel panel in _panels)
            if (panel?.Network == network)
                boxes.Add(GaugeSlots.GetBox(frame, panel.Slot).Move(Pos));
    }

    bool IPackagerFixture.IsOn(BlockPos packager) => IsRestocker && Behind == packager;

    void IPackagerFixture.CollectPromises(ICollection<PromiseQueue> queues)
    {
        foreach (GaugePanel panel in _panels)
            if (panel?.OwnPromises.IsEmpty == false)
                queues.Add(panel.OwnPromises);
    }

    void IMovedBlockEntity.OnPlacedByContraption(StructureTransform transform)
    {
        foreach (GaugePanel panel in _panels)
            panel?.ForgetConnections();
        MarkChanged();
    }

    private BlockPos Behind => Pos.Relative(AttachedBlock.OutwardOf(Level.GetBlockState(Pos)).GetOpposite());

    internal GaugePanel GetPanel(int slot) => _panels[slot];

    internal int FindSlot(float hitX, float hitY, float hitZ)
    {
        return GaugeSlots.FindNearest(GaugeFrame.Of(Level.GetBlockState(Pos)), hitX, hitY, hitZ);
    }

    internal PackagerBlockEntity FindPackager()
    {
        BlockPos pos = Behind;
        return Level.HasChunkAt(pos) && Level.GetBlockEntity(pos) is PackagerBlockEntity { ServesStock: true } packager
            ? packager
            : null;
    }

    internal bool Add(int slot, long network)
    {
        if (_panels[slot] != null)
            return false;
        _panels[slot] = new GaugePanel(this, slot, network);
        if (PanelCount > 1)
            Play(Level.GetBlockState(Pos).GetBlock().GetSoundType().PlaceSound);
        MarkChanged();
        return true;
    }

    internal bool Remove(int slot)
    {
        if (_panels[slot] is not { } panel)
            return false;
        GaugeConnections.DisconnectAll(panel);
        _panels[slot] = null;
        if (PanelCount > 0)
            Play(Level.GetBlockState(Pos).GetBlock().GetSoundType().BreakSound);
        MarkChanged();
        return true;
    }

    internal void Put(GaugePanel panel) => _panels[panel.Slot] = panel;

    internal void Take(int slot) => _panels[slot] = null;

    internal void ResendSoon() => _untilResend = ResendDelay;

    internal void MarkUnsaved() => Level.BlockEntityChanged(Pos, this);

    internal void MarkChanged()
    {
        if (Level.IsClientSide)
            return;
        MarkUnsaved();
        this.Sync();
    }

    public override void Tick()
    {
        if (Level.GetBlockState(Pos).GetBlock() is not FactoryGaugeBlock)
            return;
        if (Level.IsClientSide)
        {
            foreach (GaugePanel panel in _panels)
                panel?.Bulb.Tick(panel.IsPaused || panel.Stock.IsEnough);
            return;
        }

        if (_untilResend > 0 && --_untilResend == 0)
            this.Sync();
        if (++_age % CheckInterval == 0 && !Check())
            return;
        foreach (GaugePanel panel in _panels)
            panel?.Tick(_age);
    }

    public override void SetRemoved()
    {
        base.SetRemoved();
        if (Level is not { IsClientSide: false })
            return;
        foreach (GaugePanel panel in _panels)
            if (panel != null)
                GaugeConnections.DisconnectAll(panel);
    }

    public void FromClientTag(CompoundTag tag) => Read(tag);

    public CompoundTag ToClientTag(CompoundTag tag) => ClientTag.Fit(Write(tag, true));

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Read(tag);
    }

    public override CompoundTag Save(CompoundTag tag) => Write(base.Save(tag), false);

    private bool Check()
    {
        if (PanelCount == 0)
        {
            Level.RemoveBlock(Pos);
            return false;
        }

        if (IsRestocker == (FindPackager() != null) || !Level.HasChunkAt(Behind))
            return true;
        IsRestocker = !IsRestocker;
        MarkChanged();
        return true;
    }

    private void Play(SoundEvent sound)
    {
        SoundType sounds = Level.GetBlockState(Pos).GetBlock().GetSoundType();
        if (!Level.IsClientSide)
            StockSounds.Play(Level, Pos, sound, (sounds.Volume + 1.0f) / 2.0f, sounds.Pitch * QuietPitch);
    }

    private void Read(CompoundTag tag)
    {
        IsRestocker = tag.GetBoolean(RestockerTag);
        for (int slot = 0; slot < _panels.Length; slot++)
        {
            string name = GaugeSlots.NameOf(slot);
            if (tag.Contains(name))
                (_panels[slot] ??= new GaugePanel(this, slot, NetworkTag.None)).Load(tag.GetCompound(name));
            else
                _panels[slot] = null;
        }
    }

    private CompoundTag Write(CompoundTag tag, bool isForClient)
    {
        tag.PutBoolean(RestockerTag, IsRestocker);
        foreach (GaugePanel panel in _panels)
            if (panel != null)
                tag.Put(GaugeSlots.NameOf(panel.Slot), panel.Save(isForClient));
        return tag;
    }
}
