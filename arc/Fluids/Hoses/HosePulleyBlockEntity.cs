using System;
using Arc.Api.Transfer;
using ArcCreate.Equipment.Goggles.Info;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Fluids.Hoses;

public sealed class HosePulleyBlockEntity : KineticBlockEntity, IPosed
{
    private const string OffsetTag = "Offset";
    private const string TankTag = "Tank";
    private const string DrainTag = "Drain";
    private const string FillTag = "Fill";
    private const string EndlessTag = "Infinite";
    private const float SpeedPerBlock = 512.0f;
    private const float ShortestHose = 3.0f / 16.0f;
    private const int LookInterval = 10;
    private const double ViewDistance = 256.0 * 256.0;

    private readonly PoolDrain _drain;
    private readonly PoolFill _fill;
    private readonly HoseTank _tank;
    private float _offset;
    private float _offsetBefore;
    private int _untilLook;
    private bool _isEndless;

    public HosePulleyBlockEntity()
    {
        _drain = new PoolDrain(this);
        _fill = new PoolFill(this);
        _tank = new HoseTank(this, _drain, _fill);
    }

    float IPosed.Pose
    {
        get => _offset;
        set => _offset = _offsetBefore = value;
    }

    internal bool IsMoving { get; private set; } = true;
    internal BlockPos HoseEnd => Below(_offset);
    private float Pace => Speed / SpeedPerBlock;

    public override ulong GetType() => CreateHoses.PulleyType.GetGameType();

    public override double GetViewDistance() => ViewDistance;

    public override BlockEntity Clone()
    {
        var copy = new HosePulleyBlockEntity();
        Clone(copy);
        return copy;
    }

    internal IStorage<FluidVariant> FindStorage(Direction side)
    {
        return side == null || side == HosePulleyBlock.PipeSideOf(GetState()) ? _tank : null;
    }

    internal float GetOffset(float partialTicks)
    {
        return Math.Max(_offsetBefore + (_offset - _offsetBefore) * partialTicks, ShortestHose);
    }

    internal void Stop()
    {
        _drain.Reset();
        _fill.Reset();
    }

    protected override void OnSpeedChanged(float before)
    {
        if (Speed == 0.0f)
        {
            _offset = MathF.Round(_offset);
            IsMoving = false;
        }
        else
        {
            float next = _offset + Pace;
            IsMoving = next >= 0.0f && IsFree(next);
            if (IsMoving)
                Stop();
        }

        base.OnSpeedChanged(before);
    }

    protected override void TickClient() => Move();

    protected override void TickServer()
    {
        base.TickServer();
        if (IsRemoved())
            return;
        bool wasMoving = IsMoving;
        Move();
        if (_offset != _offsetBefore)
            MarkUnsaved();
        if (wasMoving && !IsMoving)
            RequestSync();
        _drain.Tick();
        _fill.Tick();
        bool isEndless = _drain.IsEndless || _fill.IsEndless;
        if (isEndless != _isEndless)
            RequestSync();
        _isEndless = isEndless;
        if (++_untilLook < LookInterval)
            return;
        _untilLook = 0;
        if (IsMoving || Pace <= 0.0f || !IsFree(_offset + Pace))
            return;
        IsMoving = true;
        Stop();
    }

    private void Move()
    {
        _offsetBefore = _offset;
        float next = _offset + Pace;
        if (next < 0.0f)
        {
            next = 0.0f;
            IsMoving = false;
        }

        if (!IsFree(next))
        {
            next = (int)next;
            IsMoving = false;
        }

        if (Speed == 0.0f)
            IsMoving = false;
        _offset = next;
    }

    private bool IsFree(float offset)
    {
        BlockPos end = Below(offset);
        return !Level.IsOutsideBuildHeight(end) && Level.GetBlockState(end).GetBlock().MayReplaceWithPlace(Level, end);
    }

    private BlockPos Below(float offset) => Pos.Below((int)MathF.Ceiling(offset));

    private protected override void AddGoggleInfo(InfoText text)
    {
        base.AddGoggleInfo(text);
        if (_isEndless)
            text.AddHint("create.hint.hose_pulley");
    }

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        _offset = tag.GetFloat(OffsetTag);
        _isEndless = tag.GetBoolean(EndlessTag);
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        base.ToClientTag(tag);
        tag.PutFloat(OffsetTag, _offset);
        tag.PutBoolean(EndlessTag, _isEndless);
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        _offset = _offsetBefore = tag.GetFloat(OffsetTag);
        _tank.Load(tag.GetCompound(TankTag));
        _drain.Load(tag.GetCompound(DrainTag));
        _fill.Load(tag.GetCompound(FillTag));
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        tag.PutFloat(OffsetTag, _offset);
        tag.Put(TankTag, _tank.Save());
        tag.Put(DrainTag, _drain.Save());
        tag.Put(FillTag, _fill.Save());
        return tag;
    }
}
