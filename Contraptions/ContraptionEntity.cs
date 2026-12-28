using System.Collections.Generic;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Contraptions.Interactions;
using ArcCreate.Contraptions.Networking;
using ArcCreate.Contraptions.Stabilizing;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Decoration;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions;

public abstract class ContraptionEntity : Entity
{
    private const string ContraptionTag = "Contraption";
    private const string StartedTag = "Initialized";
    private const int TouchTicks = 3;
    private const double PlacementLift = 1.0 / 16.0;

    private readonly Dictionary<Entity, int> _touching = new();
    private ListTag _savedRiders;
    private Vector3d? _exit;
    private bool _isStarted;
    private bool _isStopped;

    protected ContraptionEntity(Level level) : base(level, true)
    {
        SetSize(1.0f, 1.0f);
        NoPhysics = true;
        BlocksSpawning = false;
    }

    internal Contraption Contraption { get; private set; }
    internal IContraptionPicture Picture { get; set; }
    internal bool IsStalled => Contraption is { IsStalled: true };
    internal Vector3d Position => new(X, Y, Z);
    internal virtual Vector3d Anchor => Position;
    internal virtual Vector3d PreviousAnchor => PreviousPosition;
    internal Vector3d Moved => Position - PreviousPosition;
    internal abstract ContraptionRotation Rotation { get; }
    internal abstract float StalledAngle { get; }
    protected Vector3d PreviousPosition { get; private set; }
    protected virtual bool AllowsActors => true;

    internal abstract Vector3d ApplyRotation(Vector3d local, float partialTicks);

    internal abstract Vector3d ReverseRotation(Vector3d world, float partialTicks);

    internal virtual float GetTurnAround(DirectionAxis axis, float partialTicks) => 0.0f;

    internal abstract void FollowServer(Vector3d position, float angle);

    protected abstract void TickContraption();

    protected abstract StructureTransform CreateTransform();

    internal virtual void SetContraption(Contraption contraption)
    {
        Contraption = contraption;
        contraption.Entity = this;
        SetPos(X, Y, Z);
    }

    internal Vector3d ToWorld(Vector3d local, float partialTicks, bool fromPrevious = false)
    {
        Vector3d anchor = fromPrevious ? PreviousAnchor : Anchor;
        return ApplyRotation(local - Vector3d.Half, partialTicks) + Vector3d.Half + anchor;
    }

    internal Vector3d ToLocal(Vector3d world, float partialTicks, bool fromPrevious = false)
    {
        Vector3d anchor = fromPrevious ? PreviousAnchor : Anchor;
        return ReverseRotation(world - anchor - Vector3d.Half, partialTicks) + Vector3d.Half;
    }

    internal virtual Vector3d GetMotionAt(Vector3d world)
    {
        return ToWorld(ToLocal(world, 0.0f, true), 1.0f, true) - world + Moved;
    }

    internal virtual MovedInteraction FindInteraction(MovedBlock block, Player player)
    {
        return MovedInteraction.Of(block.State);
    }

    internal virtual Vector3d Strike(Entity entity, Vector3d motion) => motion;

    internal virtual void ShareSwitch(ItemInstance filter, bool isOn)
    {
    }

    internal void MarkTouching(Entity entity) => _touching[entity] = 0;

    internal bool IsTouching(Entity entity) => _touching.ContainsKey(entity);

    internal bool IsCarrying(Entity entity) => _touching.TryGetValue(entity, out int ticks) && ticks <= 1;

    internal virtual bool CanCollideWith(Entity entity)
    {
        if (entity == this || entity.NoPhysics || entity.GetVehicle() != null || entity.Removed)
            return false;
        if (entity is Player player && player.IsSpectator())
            return false;
        return entity is not (HangingEntity or IProjectile or Fireball or ContraptionEntity);
    }

    public override void Tick()
    {
        if (Contraption == null && Level.IsClientSide)
            ContraptionDownloads.Finish(this);
        if (Contraption == null)
        {
            if (!Level.IsClientSide)
                Remove();
            return;
        }

        _savedRiders = null;
        ForgetTouching();
        StartStep();
        if (!_isStarted)
            StartMoving();
        if (!Level.IsClientSide)
            Contraption.Storage.Tick();
        TickContraption();
        base.Tick();
    }

    private void StartMoving()
    {
        _isStarted = true;
        Contraption.RebuildColliders();
        Contraption.StartActors(Level);
        if (!Level.IsClientSide)
            JoinRiders();
    }

    private void JoinRiders()
    {
        Contraption.Parts.Join();
        Contraption.Seats.SeatBoarding();
    }

    private void ForgetTouching()
    {
        if (_touching.Count == 0)
            return;
        foreach (Entity entity in new List<Entity>(_touching.Keys))
        {
            if (_touching[entity] >= TouchTicks)
                _touching.Remove(entity);
            else
                _touching[entity]++;
        }
    }

    internal void ResetPrevious() => PreviousPosition = Position;

    protected virtual void StartStep() => ResetPrevious();

    protected void TickActors()
    {
        bool wasStalled = Contraption.IsStalled;
        bool stalls = false;
        foreach (ActorContext actor in Contraption.Actors)
        {
            TickActor(actor);
            if (Removed)
                break;
            stalls |= actor.Stalls;
        }

        if (Level.IsClientSide || Removed)
            return;
        stalls |= Contraption.Parts.AreStalled;
        Contraption.IsStalled = stalls;
        if (wasStalled == stalls)
            return;
        if (stalls)
            OnStalled();
        ContraptionPackets.SendStall(this);
    }

    private void TickActor(ActorContext actor)
    {
        ActorBehaviour behaviour = actor.Behaviour;
        Vector3d before = actor.Motion;
        Vector3d position = ToWorld(Vector3d.CentreOf(actor.Block.Pos) + behaviour.GetReach(actor), 1.0f);
        BlockPos cell = position.ToBlockPos();
        bool visits = !actor.Stalls && VisitsNewCell(actor, position, cell);
        actor.Level = Level;
        actor.Position = position;
        if (!(AllowsActors && behaviour.IsActive(actor)) && !behaviour.TicksWhileDisabled)
            return;
        if (visits)
        {
            behaviour.Visit(actor, cell);
            if (Removed)
                return;
            actor.IsFirstMovement = false;
        }

        if (before != actor.Motion)
            behaviour.OnMotionChanged(actor, before);
        if (!Removed)
            behaviour.Tick(actor);
    }

    protected virtual bool VisitsNewCell(ActorContext actor, Vector3d position, BlockPos cell)
    {
        if (actor.Position is not Vector3d before)
            return false;
        actor.Motion = position - before;
        actor.LocalMotion = ReverseRotation(actor.Motion, 1.0f);
        return before.ToBlockPos() != cell ||
               actor.IsFirstMovement && (actor.Behaviour.StartsStill || actor.LocalMotion != Vector3d.Zero);
    }

    protected virtual void OnStalled()
    {
    }

    internal virtual void ChangeBlock(BlockPos local, BlockState state)
    {
        Contraption.SetState(local, state);
        ContraptionPackets.SendBlock(this, local, state);
    }

    internal void ShowBlockData(BlockPos local, CompoundTag data)
    {
        if (!Contraption.Blocks.TryGetValue(local, out MovedBlock block))
            return;
        block.ClientData = data;
        Picture?.Reload(block);
    }

    internal void Disassemble()
    {
        if (Removed || Contraption == null)
            return;
        StructureTransform transform = CreateTransform();
        StopActors();
        ContraptionPackets.SendDisassembly(this, transform);
        StructureMover.Place(Level, Contraption, transform);
        Contraption.Seats.PlaceInWorld(Level, transform);
        Contraption.Parts.PlaceInWorld(transform);
        Remove();
        EjectPassengers();
        CarryTouching(transform);
        ContraptionSounds.PlayDisassembled(Level, Anchor.ToBlockPos());
    }

    internal void CarryTouching(StructureTransform transform)
    {
        foreach (Entity entity in _touching.Keys)
        {
            Vector3d placed = transform.Apply(ToLocal(new Vector3d(entity.X, entity.Y, entity.Z), 0.0f));
            if (Level.IsClientSide)
                entity.SetPos(placed.X, placed.Y + PlacementLift, placed.Z);
            else
                entity.TeleportTo(placed.X, placed.Y + PlacementLift, placed.Z);
        }
    }

    private void StopActors()
    {
        if (_isStopped)
            return;
        _isStopped = true;
        Contraption.StopActors();
    }

    public override void Remove()
    {
        if (!Level.IsClientSide && !Removed && Contraption != null)
            StopActors();
        base.Remove();
    }

    public override void SetPos(double x, double y, double z)
    {
        base.SetPos(x, y, z);
        if (Contraption?.Bounds is not { } bounds)
            return;
        Vector3d anchor = Anchor;
        SetBoundingBox(bounds.Move(anchor.X, anchor.Y, anchor.Z));
    }

    public sealed override void AddAdditonalSaveData(CompoundTag tag)
    {
        Contraption?.Seats.GatherForSaving();
        SaveMoved(tag, false);
    }

    public sealed override void ReadAdditionalSaveData(CompoundTag tag)
    {
        LoadMoved(tag);
        if (!Level.IsClientSide && tag.Contains(RidingTag, Tag.TagList))
            _savedRiders = tag.GetList(RidingTag, Tag.TagCompound);
    }

    internal ListTag TakeSavedRiders()
    {
        ListTag riders = GetPassengers().Count == 0 ? _savedRiders : null;
        _savedRiders = null;
        return riders;
    }

    internal virtual void SaveMoved(CompoundTag tag, bool forClients)
    {
        if (Contraption != null)
            tag.Put(ContraptionTag, ContraptionData.Save(Contraption, forClients));
        tag.PutBoolean(StartedTag, _isStarted);
    }

    internal virtual void LoadMoved(CompoundTag tag)
    {
        if (!tag.Contains(ContraptionTag) ||
            ContraptionData.Load(tag.GetCompound(ContraptionTag), Level.IsClientSide) is not { } loaded)
            return;
        SetContraption(loaded);
        ResetPrevious();
    }

    public override bool CanAddPassenger(Entity passenger)
    {
        return passenger is StabilizedContraptionEntity ||
               Contraption != null && Contraption.Seats.Expects(passenger);
    }

    public override void AddPassenger(Entity passenger)
    {
        base.AddPassenger(passenger);
        if (Level.IsClientSide)
            return;
        Contraption?.Seats.Welcome(passenger);
        RiderPackets.SendRidersOf(this);
    }

    public override bool StartRiding(Entity vehicle, bool force)
    {
        if (!base.StartRiding(vehicle, force))
            return false;
        if (!Level.IsClientSide)
            RiderPackets.SendRidersOf(vehicle);
        return true;
    }

    public override void RemovePassenger(Entity passenger)
    {
        bool isLeaving = passenger != null && !Level.IsClientSide && Contraption != null;
        _exit = isLeaving ? Contraption.Seats.FindPlace(passenger) : null;
        base.RemovePassenger(passenger);
        if (isLeaving)
            Contraption.Seats.Release(passenger);
    }

    public override void FillIndirectPassengers(ulong type, SortedSet<Entity> passengers)
    {
        if (type != EntityType.ServerPlayer)
            base.FillIndirectPassengers(type, passengers);
    }

    public override void PositionRider(Entity passenger)
    {
        if (HasPassenger(passenger))
            Contraption?.Seats.Carry(passenger);
    }

    public override bool GetDismountLocationForPassenger(LivingEntity passenger, ref double x, ref double y,
        ref double z)
    {
        if (_exit is not { } exit)
            return false;
        x = exit.X;
        y = exit.Y;
        z = exit.Z;
        passenger.OnGround = false;
        return true;
    }

    public override int GetPistonPushReaction() => (int)PistonPushReaction.Ignore;

    public override void DefineSynchedData()
    {
    }

    public override bool Hurt(DamageSource source, float amount) => false;

    public override bool IsPickable() => false;

    public override bool IsIgnoringBlockTriggers() => true;

    public override bool UpdateInWaterState() => false;

    public override void DoWaterSplashEffect()
    {
    }

    public override void OutOfWorld()
    {
        EjectPassengers();
        base.OutOfWorld();
    }
}
