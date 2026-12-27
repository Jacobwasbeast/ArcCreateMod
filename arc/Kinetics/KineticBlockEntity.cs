using System.Collections.Generic;
using Arc.Api.BlockEntities;
using Arc.Api.Util;
using ArcCreate.Equipment.Goggles.Info;
using ArcCreate.Ponder.Levels;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Kinetics;

public abstract class KineticBlockEntity : BlockEntity, IBlockEntityClientSerializable, ITickable,
    IReorientable, IGoggleInfo, IHoverInfo
{
    private const string SpeedTag = "Speed";
    private const string SourceTag = "Source";
    private const string NetworkTag = "Network";
    private const string IdTag = "Id";
    private const string StressTag = "Stress";
    private const string CapacityTag = "Capacity";
    private const string SizeTag = "Size";
    private const string AddedStressTag = "AddedStress";
    private const string AddedCapacityTag = "AddedCapacity";
    private const string OverstressedTag = "Overstressed";
    private const int FlickerPerChange = 5;

    private readonly StressFlash _stressFlash = new();
    private KineticNetwork _network;
    private long? _savedNetwork;
    private bool _connectNeeded = true;
    private bool _networkChanged;
    private bool _syncNeeded;
    private int _untilCheck;
    private Block _standsIn;
    private bool _fitsBlock;
    private float _networkCapacity;
    private float _networkStress;
    private int _networkSize;
    private float _impact;
    private float _capacity;

    public float TheoreticalSpeed { get; protected set; }
    public bool Overstressed { get; private set; }
    public float Speed => Overstressed ? 0.0f : TheoreticalSpeed;
    internal BlockPos? Source { get; private set; }
    internal TurnTarget? TurnGoal { get; private protected set; }
    internal int Flicker { get; private set; }
    internal float StressFlash => _stressFlash.Strength;
    internal bool IsGenerating => GeneratedSpeed != 0.0f;
    internal float AppliedStress => _impact * System.Math.Abs(TheoreticalSpeed);
    internal float ProvidedCapacity => _capacity * System.Math.Abs(GeneratedSpeed);
    internal float StressImpact => GetState().GetBlock() is KineticBlock block ? block.StressImpact : 0.0f;
    internal bool IsFastEnough => System.Math.Abs(Speed) >= MinimumSpeed;
    protected virtual float MinimumSpeed => 0.0f;
    protected virtual float GeneratedSpeed => 0.0f;
    protected virtual bool SetsTurnGoal => false;
    protected float NetworkCapacity => _networkCapacity;
    protected float NetworkStress => _networkStress;

    private bool IsOverloaded =>
        _networkCapacity < _networkStress && WorldRules.IsOn(Level, WorldRules.Stress);

    internal KineticNetwork Network
    {
        get
        {
            RestoreNetwork();
            return _network;
        }
    }

    internal bool FitsBlock
    {
        get
        {
            Block block = GetState().GetBlock();
            if (block != _standsIn)
            {
                _standsIn = block;
                _fitsBlock = CreateRegistry.Fits(this, block);
            }

            return _fitsBlock;
        }
    }

    internal static void ForgetRotation(CompoundTag tag)
    {
        tag.Remove(SpeedTag);
        tag.Remove(SourceTag);
        tag.Remove(NetworkTag);
        TurnTarget.Forget(tag);
    }

    internal BlockState GetState() => Level.GetBlockState(Pos);

    internal virtual float GetShaftRatio(Direction side) => 1.0f;

    internal virtual float GetLinkRatio(KineticBlockEntity other) => 0.0f;

    internal virtual bool Regulates(KineticBlockEntity other) => false;

    internal virtual float GetRegulatedSpeed(KineticBlockEntity other, bool isForOther) => 0.0f;

    internal virtual void AddFarNeighbours(List<BlockPos> neighbours)
    {
    }

    internal void ScheduleConnect() => _connectNeeded = true;

    public override void Tick()
    {
        if (!Level.IsClientSide)
        {
            TickServer();
            return;
        }

        if (!FitsBlock)
            return;
        _stressFlash.Tick(Level, Pos, Overstressed);
        if (Speed != 0.0f)
            ((KineticBlock)GetState().GetBlock()).MakeNoise(this);
        TickClient();
    }

    protected virtual void TickClient()
    {
    }

    protected virtual void TickServer()
    {
        if (Level is not SceneLevel && !TickRotation())
            return;
        if (!_syncNeeded)
            return;
        _syncNeeded = false;
        this.Sync();
    }

    private bool TickRotation()
    {
        RestoreNetwork();
        if (_connectNeeded)
        {
            _connectNeeded = false;
            Connect();
            if (IsRemoved())
                return false;
        }

        if (_untilCheck-- <= 0)
        {
            _untilCheck = KineticSettings.CheckInterval.Value;
            CheckSource();
        }

        if (Flicker > 0)
            Flicker--;
        if (_networkChanged)
        {
            _networkChanged = false;
            Network?.Update();
        }

        return true;
    }

    internal void TurnAt(float speed)
    {
        float before = Speed;
        TheoreticalSpeed = speed;
        OnSpeedChanged(before);
    }

    protected void Connect() => RotationPropagator.Connect(this);

    protected void DetachNeighbours() => RotationPropagator.Disconnect(this, GetState());

    internal void Disconnect(BlockState state)
    {
        Network?.Remove(this);
        RotationPropagator.Disconnect(this, state);
        _network = null;
    }

    void IReorientable.Reorient(BlockState state) => Reorient(state);

    internal virtual void Reorient(BlockState turned)
    {
        Disconnect(GetState());
        RemoveSource();
        Level.SetBlock(Pos, turned, Block.UpdateAll, false);
        ScheduleConnect();
    }

    internal void Switch(BlockState changed, int flags = Block.UpdateClients)
    {
        DetachNeighbours();
        Level.SetBlock(Pos, changed, flags, false);
        ScheduleConnect();
    }

    internal void Unload()
    {
        if (_network == null)
            return;
        _savedNetwork = _network.Id;
        _network.Unload(this);
        _network = null;
    }

    internal void Drive(KineticBlockEntity source, float speed)
    {
        float before = Speed;
        Source = source.Pos;
        Join(source.Network);
        TheoreticalSpeed = speed;
        if (!SetsTurnGoal)
            TurnGoal = source.TurnGoal;
        OnDriven(source);
        OnSpeedChanged(before);
    }

    protected virtual void OnDriven(KineticBlockEntity source)
    {
    }

    internal virtual void RemoveSource()
    {
        float before = Speed;
        TheoreticalSpeed = 0.0f;
        Source = null;
        TurnGoal = null;
        Join(null);
        OnSpeedChanged(before);
    }

    protected void LeadNewNetwork()
    {
        Source = null;
        Join(KineticNetworks.GetOrCreate(Level, Pos.CompressBlockPos()));
    }

    protected void Join(KineticNetwork network)
    {
        KineticNetwork current = Network;
        if (current == network)
            return;
        current?.Remove(this);
        _network = network;
        if (network != null)
        {
            var block = (KineticBlock)GetState().GetBlock();
            _impact = block.StressImpact;
            _capacity = GetCapacity(block);
            network.Add(this);
        }

        MarkUnsaved();
    }

    protected virtual float GetCapacity(KineticBlock block) => block.StressCapacity;

    protected void RefreshCapacity()
    {
        if (Network != null && GetState().GetBlock() is KineticBlock block)
            _capacity = GetCapacity(block);
    }

    private void RestoreNetwork()
    {
        if (_savedNetwork is not long id)
            return;
        _savedNetwork = null;
        _network = KineticNetworks.GetOrCreate(Level, id);
        _network.Restore(this, _networkCapacity, _networkStress, _networkSize);
        SetOverstressed(IsOverloaded);
        if (GetState().GetBlock() is not KineticBlock block)
            return;
        float capacity = GetCapacity(block);
        if (_impact == block.StressImpact && _capacity == capacity)
            return;
        _impact = block.StressImpact;
        _capacity = capacity;
        MarkNetworkChanged();
    }

    internal void MarkNetworkChanged() => _networkChanged = true;

    internal void Follow(float capacity, float stress, int size)
    {
        _networkCapacity = capacity;
        _networkStress = stress;
        _networkSize = size;
        MarkUnsaved();
        SetOverstressed(IsOverloaded);
        OnNetworkChanged();
    }

    protected virtual void OnNetworkChanged()
    {
    }

    private void SetOverstressed(bool overstressed)
    {
        if (overstressed == Overstressed)
            return;
        float before = Speed;
        Overstressed = overstressed;
        OnSpeedChanged(before);
    }

    protected virtual void OnSpeedChanged(float before)
    {
        float now = Speed;
        if (System.Math.Sign(before) != System.Math.Sign(now))
            Flicker += FlickerPerChange;
        _syncNeeded = true;
        MarkUnsaved();
    }

    protected void RequestSync() => _syncNeeded = true;

    protected void MarkUnsaved() => Level.BlockEntityChanged(Pos, this);

    private void CheckSource()
    {
        if (Source is not BlockPos source)
        {
            if (TheoreticalSpeed != 0.0f && !IsGenerating)
                RemoveSource();
            return;
        }

        if (Network == null)
        {
            RemoveSource();
            return;
        }

        if (!Level.HasChunkAt(source))
            return;
        if (Level.GetBlockEntity(source) is KineticBlockEntity entity && entity.TheoreticalSpeed != 0.0f)
            return;
        DetachNeighbours();
        RemoveSource();
    }

    void IGoggleInfo.AddGoggleInfo(InfoText text) => AddGoggleInfo(text);

    void IHoverInfo.AddHoverInfo(InfoText text, bool isSneaking) => AddHoverInfo(text, isSneaking);

    private protected virtual void AddGoggleInfo(InfoText text)
    {
        if (StressImpact == 0.0f)
            return;
        text.Add().Tell("create.gui.goggles.kinetic_stats");
        KineticInfo.AddImpact(text, this);
    }

    private protected virtual void AddHoverInfo(InfoText text, bool isSneaking)
    {
        KineticInfo.AddProblem(text, this);
    }

    public virtual void FromClientTag(CompoundTag tag)
    {
        TheoreticalSpeed = tag.GetFloat(SpeedTag);
        bool overstressed = tag.GetBoolean(OverstressedTag);
        if (overstressed != Overstressed && TheoreticalSpeed != 0.0f)
            _stressFlash.Trigger();
        Overstressed = overstressed;
        Source = LoadSource(tag);
    }

    public virtual CompoundTag ToClientTag(CompoundTag tag)
    {
        tag.PutFloat(SpeedTag, TheoreticalSpeed);
        tag.PutBoolean(OverstressedTag, Overstressed);
        SaveSource(tag);
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        TheoreticalSpeed = tag.GetFloat(SpeedTag);
        Source = LoadSource(tag);
        TurnGoal = TurnTarget.Load(tag);
        if (!tag.Contains(NetworkTag))
            return;
        CompoundTag network = tag.GetCompound(NetworkTag);
        _savedNetwork = network.GetLong(IdTag);
        _networkStress = network.GetFloat(StressTag);
        _networkCapacity = network.GetFloat(CapacityTag);
        _networkSize = network.GetInt(SizeTag);
        _impact = network.GetFloat(AddedStressTag);
        _capacity = network.GetFloat(AddedCapacityTag);
        Overstressed = _networkCapacity < _networkStress;
        _connectNeeded = false;
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        tag.PutFloat(SpeedTag, TheoreticalSpeed);
        SaveSource(tag);
        TurnTarget.Save(tag, TurnGoal);
        long? id = _network?.Id ?? _savedNetwork;
        if (!id.HasValue)
            return tag;
        var network = new CompoundTag();
        network.PutLong(IdTag, id.Value);
        network.PutFloat(StressTag, _networkStress);
        network.PutFloat(CapacityTag, _networkCapacity);
        network.PutInt(SizeTag, _networkSize);
        network.PutFloat(AddedStressTag, _impact);
        network.PutFloat(AddedCapacityTag, _capacity);
        tag.Put(NetworkTag, network);
        return tag;
    }

    private void SaveSource(CompoundTag tag)
    {
        if (Source is BlockPos source)
            tag.PutLong(SourceTag, (source - Pos).CompressBlockPos());
    }

    private BlockPos? LoadSource(CompoundTag tag)
    {
        return tag.Contains(SourceTag) ? Pos + BlockPos.DecompressBlockPos(tag.GetLong(SourceTag)) : null;
    }
}
