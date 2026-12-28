using System.Collections.Generic;
using Arc.Api.BlockEntities;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Collisions;
using ArcCreate.Contraptions.Controls;
using ArcCreate.Contraptions.Glue;
using ArcCreate.Contraptions.Movement;
using ArcCreate.Contraptions.Riding;
using ArcCreate.Contraptions.Stabilizing;
using ArcCreate.Contraptions.Storage;
using ArcCreate.Decoration.Doors;
using ArcCreate.Decoration.Seats;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions;

public abstract class Contraption
{
    private readonly Dictionary<BlockPos, MovedBlock> _blocks = new();
    private readonly List<ActorContext> _actors = new();
    private readonly ColliderList _colliders = new();
    private MovedStorage _storage;
    private bool _hasOldColliders;

    protected Contraption()
    {
        Seats = new ContraptionSeats(this);
        Parts = new StabilizedParts(this);
        Switches = new SwitchedActors(this);
    }

    internal IReadOnlyDictionary<BlockPos, MovedBlock> Blocks => _blocks;
    internal List<ActorContext> Actors => _actors;

    internal bool BreaksBlocks
    {
        get
        {
            foreach (ActorContext actor in _actors)
                if (actor.Behaviour.BreaksBlocks)
                    return true;
            return false;
        }
    }

    internal ContraptionGlue Glue { get; } = new();
    internal MovedStorage Storage => _storage ??= new MovedStorage(this);

    internal ColliderList Colliders
    {
        get
        {
            if (_hasOldColliders)
                RebuildColliders();
            return _colliders;
        }
    }

    internal ContraptionSeats Seats { get; }
    internal StabilizedParts Parts { get; }
    internal SwitchedActors Switches { get; }
    internal virtual ControlsTask Controls => ActorSwitchTask.Instance;
    internal ContraptionEntity Entity { get; set; }
    internal BlockPos Anchor { get; set; }
    internal AABB Bounds { get; set; }
    internal bool IsStalled { get; set; }
    internal int Version { get; private set; }
    internal virtual BlockPos Origin => Anchor;
    internal abstract string TypeId { get; }

    internal virtual bool IsAnchor(BlockPos pos) => pos == Anchor;

    internal virtual bool CanTake(Level level, BlockPos pos, BlockState state)
    {
        return BlockMovement.Of(state).IsAllowed(level, pos, state);
    }

    internal virtual bool KeepsInWorld(Level level, BlockPos pos, BlockState state) => false;

    internal virtual bool MergesIntoWorld(Level level, BlockPos pos, BlockState state) => false;

    internal virtual bool Stabilizes(Direction facing, BlockPos local) => false;

    internal virtual PortalView GetView(BlockPos local) => PortalView.Shown;

    internal virtual DoorControl? FindDoorControl(Level level) => null;

    internal virtual void SaveDetails(CompoundTag tag)
    {
    }

    internal virtual void LoadDetails(CompoundTag tag)
    {
    }

    internal void AddBlock(Level level, BlockPos pos)
    {
        BlockPos local = pos - Origin;
        BlockState state = level.GetBlockState(pos);
        BlockEntity entity = level.GetBlockEntity(pos);
        MovedStorage.Prepare(entity);
        state = BlockMovement.Of(state).Capture(level, pos, state);
        if (!state.GetBlock().BlockEntity)
            entity = null;
        if (!Add(new MovedBlock(local, state, SaveEntity(entity), SaveForClients(entity))))
            return;
        if (state.GetBlock() is SeatBlock && SeatBlock.FindRider(level, pos) is { } rider)
            Seats.Board(local, rider);
        var cell = new AABB(local.X, local.Y, local.Z, local.X + 1.0, local.Y + 1.0, local.Z + 1.0);
        Bounds = Bounds == null ? cell : AABB.NewPermanent(Bounds.Minmax(cell));
        OnBlockAdded(local, state);
    }

    internal bool Add(MovedBlock block)
    {
        if (!_blocks.TryAdd(block.Pos, block))
            return false;
        if (ActorBehaviour.Of(block.State) is { } behaviour)
            _actors.Add(new ActorContext(this, block, behaviour));
        return true;
    }

    internal ActorContext FindActor(BlockPos local)
    {
        foreach (ActorContext actor in _actors)
            if (actor.Block.Pos == local)
                return actor;
        return null;
    }

    internal void Drop(BlockPos local)
    {
        _blocks.Remove(local);
        _actors.RemoveAll(actor => actor.Block.Pos == local);
    }

    internal void SetState(BlockPos local, BlockState state)
    {
        if (!_blocks.TryGetValue(local, out MovedBlock block))
            return;
        block.State = state;
        MarkChanged();
    }

    protected void MarkChanged()
    {
        Version++;
        _hasOldColliders = true;
    }

    internal void ShareStorage(Contraption other)
    {
        _storage = other.Storage;
        _storage.Join(this);
    }

    internal void StartActors(Level level)
    {
        foreach (ActorContext actor in _actors)
        {
            actor.Level = level;
            actor.Behaviour.Start(actor);
        }

        Switches.Start();
    }

    internal void StopActors()
    {
        foreach (ActorContext actor in _actors)
        {
            if (actor.Level != null)
                actor.Behaviour.Stop(actor);
            actor.Halt();
        }
    }

    internal virtual void RebuildColliders()
    {
        _hasOldColliders = false;
        _colliders.Clear();
        ContraptionLevel level = ContraptionLevel.Of(Entity.Level);
        level.Show(this);
        var boxes = new List<AABB>();
        foreach (MovedBlock block in _blocks.Values)
        {
            boxes.Clear();
            AddCollision(level, block, boxes);
            foreach (AABB box in boxes)
                _colliders.Add(box);
        }
    }

    protected static void AddCollision(Level level, MovedBlock block, List<AABB> boxes)
    {
        BlockPos pos = block.Pos;
        block.State.GetBlock().AddCollisionAABBs(block.State, level, pos,
            AABB.NewTemp(pos.X, pos.Y, pos.Z, pos.X + 1.0, pos.Y + 2.0, pos.Z + 1.0), boxes, null, false);
    }

    protected virtual void OnBlockAdded(BlockPos local, BlockState state)
    {
    }

    protected void Search(Level level, Direction pushed)
    {
        BlockState state = level.GetBlockState(Origin);
        if (!BlockMovement.Of(state).IsBrittle(state))
            Search(level, pushed, new[] { Origin });
    }

    protected void Search(Level level, Direction pushed, IReadOnlyList<BlockPos> starts)
    {
        var search = new StructureSearch(this, level, pushed);
        foreach (BlockPos start in starts)
            search.Add(start);
        search.Run();
        Glue.Add(search.Glue);
    }

    protected void WidenBoundsAround(DirectionAxis axis)
    {
        int furthest = 0;
        foreach (BlockPos pos in _blocks.Keys)
        {
            int along = AxisMath.Along(axis, pos);
            furthest = System.Math.Max(furthest, pos.X * pos.X + pos.Y * pos.Y + pos.Z * pos.Z - along * along);
        }

        int radius = (int)System.Math.Ceiling(System.Math.Sqrt(furthest));
        double low = -radius - 1.0;
        double high = radius + 2.0;
        Bounds = new AABB(axis == DirectionAxis.X ? Bounds.MinX : low, axis == DirectionAxis.Y ? Bounds.MinY : low,
            axis == DirectionAxis.Z ? Bounds.MinZ : low, axis == DirectionAxis.X ? Bounds.MaxX : high,
            axis == DirectionAxis.Y ? Bounds.MaxY : high, axis == DirectionAxis.Z ? Bounds.MaxZ : high);
    }

    private static CompoundTag SaveEntity(BlockEntity entity)
    {
        if (entity == null)
            return null;
        CompoundTag tag = entity.Save(new CompoundTag());
        KineticBlockEntity.ForgetRotation(tag);
        return tag;
    }

    private static CompoundTag SaveForClients(BlockEntity entity)
    {
        if (entity == null)
            return null;
        CompoundTag tag = entity is IBlockEntityClientSerializable synced
            ? synced.ToClientTag(new CompoundTag())
            : entity.GetUpdateTag() ?? new CompoundTag();
        KineticBlockEntity.ForgetRotation(tag);
        return tag;
    }
}
