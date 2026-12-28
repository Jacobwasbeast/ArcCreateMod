using System;
using System.Collections.Generic;
using Arc.Api.BlockEntities;
using Arc.Api.Util;
using ArcCreate.Advancements;
using ArcCreate.Contraptions;
using ArcCreate.Redstone.DisplayLinks.Sources;
using ArcCreate.Redstone.Links;
using ArcCreate.Stock.Gauges;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Redstone.DisplayLinks;

public sealed class DisplayLinkBlockEntity : BlockEntity, ITickable, IBlockEntityClientSerializable, IMovedBlockEntity,
    IGaugeLink
{
    private const string OffsetTag = "TargetOffset";
    private const string LineTag = "TargetLine";
    private const string SourceTag = "Source";
    private const string NameTag = "Id";
    private const string PulseTag = "Pulse";

    private BlockPos _offset;
    private int _refreshTicks;
    private bool _isPulsing;

    public DisplayLinkBlockEntity()
    {
        Gauges = new GaugeLinks(this, this);
    }

    internal GaugeLinks Gauges { get; }
    internal LinkGlow Glow { get; } = new();
    internal DisplaySource Source { get; private set; }
    internal CompoundTag Config { get; private set; } = new();
    internal int TargetLine { get; private set; }
    internal bool HasTarget => _offset != BlockPos.Zero;
    internal BlockPos TargetPos => Pos + _offset;

    internal BlockPos SourcePos
    {
        get
        {
            if (Gauges.Places.Count > 0)
                return Gauges.Places[0].Pos;
            BlockState state = Level.GetBlockState(Pos);
            return state.GetBlock() is DisplayLinkBlock
                ? Pos.Relative(DisplayLinkBlock.FacingOf(state).GetOpposite())
                : Pos;
        }
    }

    GaugeLinks IGaugeLink.Gauges => Gauges;

    bool IGaugeLink.FeedsGauges => false;

    bool IGaugeLink.PausesGauges => false;

    bool IGaugeLink.IsRedstone => false;

    public override ulong GetType() => CreateDisplayLinks.LinkType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new DisplayLinkBlockEntity
        {
            Source = Source, Config = Config.Copy(), TargetLine = TargetLine, _offset = _offset
        };
        Clone(copy);
        return copy;
    }

    void IGaugeLink.OnGaugesChanged() => Transfer();

    void IMovedBlockEntity.OnPlacedByContraption(StructureTransform transform)
    {
        _offset = transform.ApplyOffset(_offset);
        Update();
    }

    internal void Aim(BlockPos target)
    {
        _offset = target - Pos;
        Update();
    }

    internal void Configure(string name, CompoundTag settings, int line)
    {
        DisplaySource source = DisplaySources.Find(name);
        if (source != null && Contains(DisplaySources.At(Level, SourcePos), source))
        {
            if (source != Source)
                Config = new CompoundTag();
            Source = source;
            var context = new DisplayContext(this);
            foreach (DisplayOption option in source.GetOptions(context))
                option.Copy(settings, Config);
            source.Prepare(context, Config);
        }

        TargetLine = Math.Max(line, 0);
        Transfer();
        Update();
    }

    public override void Tick()
    {
        if (Level.IsClientSide)
        {
            Glow.Tick();
        }
        else
        {
            Gauges.Tick();
            if (Source != null && ++_refreshTicks >= Source.RefreshTicks)
                Refresh();
        }
    }

    internal void Refresh()
    {
        _refreshTicks = 0;
        BlockState state = Level.GetBlockState(Pos);
        if (state.GetBlock() is DisplayLinkBlock && !DisplayLinkBlock.IsPowered(state))
            Transfer();
    }

    internal void Restart()
    {
        if (Source == null)
            return;
        _refreshTicks = 0;
        Source.OnSignalReset(new DisplayContext(this));
        Transfer();
    }

    internal void CountItems(int count)
    {
        if (Source is not IItemCounter counter || DisplayLinkBlock.IsPowered(Level.GetBlockState(Pos)))
            return;
        counter.OnItemsPassed(new DisplayContext(this), count);
        Transfer();
    }

    private void Transfer()
    {
        BlockPos sourcePos = SourcePos;
        if (Source == null || !Level.HasChunkAt(sourcePos) || !Level.HasChunkAt(TargetPos))
            return;
        if (!Contains(DisplaySources.At(Level, sourcePos), Source))
        {
            Source = null;
            Config = new CompoundTag();
            Update();
            return;
        }

        if (DisplayTargets.At(Level, TargetPos) is not { } target)
            return;
        var context = new DisplayContext(this);
        IReadOnlyList<DisplayRow> rows = Source.Read(context, target.Measure(Level, TargetPos));
        target.Write(context, TargetLine, rows);
        _isPulsing = true;
        Update();
        _isPulsing = false;
        BrassAdvancements.DisplayLink.AwardTo(this);
    }

    public void FromClientTag(CompoundTag tag)
    {
        Read(tag);
        if (tag.GetBoolean(PulseTag))
            Glow.Flash();
    }

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        Write(tag);
        tag.PutBoolean(PulseTag, _isPulsing);
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Read(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        Write(tag);
        return base.Save(tag);
    }

    private static bool Contains(IReadOnlyList<DisplaySource> sources, DisplaySource source)
    {
        for (int i = 0; i < sources.Count; i++)
            if (sources[i] == source)
                return true;
        return false;
    }

    private void Update()
    {
        Level.BlockEntityChanged(Pos, this);
        this.Sync();
    }

    private void Read(CompoundTag tag)
    {
        _offset = BlockPos.DecompressBlockPos(tag.GetLong(OffsetTag));
        TargetLine = tag.GetInt(LineTag);
        Gauges.Load(tag);
        Config = tag.GetCompound(SourceTag).Copy();
        Source = DisplaySources.Find(Config.GetString(NameTag));
    }

    private void Write(CompoundTag tag)
    {
        tag.PutLong(OffsetTag, _offset.CompressBlockPos());
        tag.PutInt(LineTag, TargetLine);
        Gauges.Save(tag);
        if (Source == null)
            return;
        CompoundTag config = Config.Copy();
        config.PutString(NameTag, Source.Name);
        tag.Put(SourceTag, config);
    }
}
