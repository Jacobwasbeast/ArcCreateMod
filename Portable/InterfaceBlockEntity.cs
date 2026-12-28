using System;
using Arc.Api.BlockEntities;
using Arc.Api.Util;
using ArcCreate.Advancements;
using ArcCreate.Contraptions;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Portable;

public abstract class InterfaceBlockEntity : BlockEntity, IBlockEntityClientSerializable, ITickable
{
    private const double SearchRange = 3.0;

    private const int AnimationTicks = 4;
    private const int ConnectTicks = 6 + AnimationTicks * 2;
    private const int HeldTicks = 2;
    private const float FurthestDistance = 2.0f;
    private const string TimerTag = "Timer";
    private const string DistanceTag = "Distance";
    private const string PoweredTag = "Powered";

    private ContraptionEntity _linked;
    private int _timer;
    private int _heldTicks;
    private float _extended;
    private float _wasExtended;
    private bool _isStarted;

    internal bool IsPowered { get; private set; }
    internal float Distance { get; private set; }
    internal bool IsLinked => _linked != null;

    internal bool IsConnected => _timer >= AnimationTicks &&
                                 _timer <= LogisticsSettings.InterfaceTimeout.Value + AnimationTicks;

    internal bool IsDone => _timer <= AnimationTicks;

    internal abstract void SetSource(Contraption contraption);

    internal void Hold() => _heldTicks = HeldTicks;

    internal void Link(ContraptionEntity contraption, float distance)
    {
        if (_linked == contraption)
            return;
        SetSource(contraption.Contraption);
        _linked = contraption;
        Distance = Math.Min(FurthestDistance, distance);
        _timer = ConnectTicks;
        UpdateNeighbours();
        Publish();
    }

    private void Unlink()
    {
        if (Level.IsClientSide)
            return;
        SetSource(null);
        _linked = null;
        UpdateNeighbours();
    }

    internal bool CanTransfer()
    {
        if (_linked is { Removed: true })
            Unlink();
        return _linked != null && IsConnected;
    }

    internal void OnTransferred()
    {
        _timer = LogisticsSettings.InterfaceTimeout.Value + AnimationTicks;
        AndesiteAdvancements.PortableInterface.AwardTo(this);
        Publish();
    }

    internal void CheckPower()
    {
        bool isPowered = Level.HasNeighborSignal(Pos);
        if (isPowered == IsPowered)
            return;
        IsPowered = isPowered;
        if (isPowered)
            Unlink();
        else
            CallContraptions();
        Publish();
    }

    public override void Tick()
    {
        if (!_isStarted)
            Start();
        _wasExtended = _extended;
        bool wasConnected = IsConnected;
        if (_heldTicks > 0 && --_heldTicks == 0 && !Level.IsClientSide)
        {
            Unlink();
            _timer = AnimationTicks - 1;
            Publish();
            return;
        }

        _timer = Math.Min(_timer, LogisticsSettings.InterfaceTimeout.Value + AnimationTicks * 2);
        if (CanCountDown())
            CountDown();
        if (wasConnected != IsConnected && !Level.IsClientSide)
            UpdateSignal();
        _extended = GetExtension();
    }

    internal float GetReach(float partialTicks)
    {
        float extended = _wasExtended + (_extended - _wasExtended) * partialTicks;
        return extended * extended * Distance / 2.0f;
    }

    private void Start()
    {
        _isStarted = true;
        if (Level.IsClientSide)
            return;
        IsPowered = Level.HasNeighborSignal(Pos);
        if (!IsPowered)
            CallContraptions();
    }

    private bool CanCountDown()
    {
        if (_timer > AnimationTicks)
            return true;
        return _timer > 0 && _heldTicks == 0 && (!Level.IsClientSide || _timer != AnimationTicks);
    }

    private void CountDown()
    {
        _timer--;
        if (_timer == AnimationTicks - 1 && !Level.IsClientSide)
            Publish();
        if (_timer <= 0 || IsPowered)
            Unlink();
    }

    private float GetExtension()
    {
        if (IsConnected)
            return 1.0f;
        return _timer < AnimationTicks
            ? _timer / (float)AnimationTicks
            : 1.0f - (_timer - LogisticsSettings.InterfaceTimeout.Value - AnimationTicks) / (float)AnimationTicks;
    }

    private void CallContraptions()
    {
        var area = new AABB(Pos.X - SearchRange, Pos.Y - SearchRange, Pos.Z - SearchRange, Pos.X + SearchRange + 1.0,
            Pos.Y + SearchRange + 1.0, Pos.Z + SearchRange + 1.0);
        foreach (Entity entity in Level.GetEntitiesOfClass(typeof(ContraptionEntity), area))
            InterfaceActor.Refresh((ContraptionEntity)entity);
    }

    private void UpdateNeighbours() => Level.UpdateNeighborsAt(Pos, Level.GetBlockState(Pos).GetBlock(), true);

    private void UpdateSignal()
    {
        Level.BlockEntityChanged(Pos, this);
        Level.UpdateNeighbourForOutputSignal(Pos, Level.GetBlockState(Pos).GetBlock());
    }

    private void Publish()
    {
        Level.BlockEntityChanged(Pos, this);
        this.Sync();
    }

    public void FromClientTag(CompoundTag tag)
    {
        _timer = tag.GetInt(TimerTag);
        Distance = tag.GetFloat(DistanceTag);
        IsPowered = tag.GetBoolean(PoweredTag);
    }

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        tag.PutInt(TimerTag, _timer);
        tag.PutFloat(DistanceTag, Distance);
        tag.PutBoolean(PoweredTag, IsPowered);
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        FromClientTag(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        return ToClientTag(tag);
    }
}
