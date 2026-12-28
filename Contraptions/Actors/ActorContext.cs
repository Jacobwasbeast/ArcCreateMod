using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Actors;

public sealed class ActorContext
{
    private const string PositionTag = "Position";
    private const string MotionTag = "Motion";
    private const string LocalMotionTag = "RelativeMotion";
    private const string StallTag = "Stall";
    private const string FirstTag = "FirstMovement";
    private const string DisabledTag = "Disabled";
    internal const string StillTimerTag = "StationaryTimer";
    private const string DataTag = "Data";
    private const int DoubleTagType = 6;
    private const double LeastTowards = 0.125;
    private const double SlowestShown = 1.0 / 512.0;
    private const double SpeedPerMotion = 1000.0;
    private const int SpeedStep = 100;
    private const float StalledSpeed = 700.0f;

    internal ActorContext(Contraption contraption, MovedBlock block, ActorBehaviour behaviour)
    {
        Contraption = contraption;
        Block = block;
        Behaviour = behaviour;
    }

    public Contraption Contraption { get; }
    public MovedBlock Block { get; }
    public ActorBehaviour Behaviour { get; }
    public BlockState State => Block.State;
    public Level Level { get; internal set; }
    public Vector3d? Position { get; internal set; }
    public Vector3d Motion { get; internal set; }
    public Vector3d LocalMotion { get; internal set; }
    public CompoundTag Data { get; private set; } = new();
    public object Scratch { get; set; }
    public bool Stalls { get; set; }
    public bool IsDisabled { get; internal set; }

    internal float AnimationSpeed
    {
        get
        {
            if (IsDisabled)
                return 0.0f;
            if (Contraption.Entity.Level.IsClientSide && Contraption.IsStalled)
                return StalledSpeed;
            double length = Motion.Length;
            return length < SlowestShown ? 0.0f : -((int)(length * SpeedPerMotion + SpeedStep) / SpeedStep * SpeedStep);
        }
    }

    internal bool IsStill => Data.Contains(StillTimerTag);
    internal bool IsFirstMovement { get; set; } = true;

    internal BlockEntity FindShown() => Contraption.Entity.Picture?.Find(Block.Pos);

    public Vector3d Turn(Vector3d local) => Contraption.Entity.ApplyRotation(local, 1.0f);

    internal Direction Turn(Direction local) => Turn(Vector3d.StepOf(local)).GetNearest();

    internal bool IsHeadedTowards(Direction local)
    {
        return LocalMotion.Normalize().Dot(Vector3d.StepOf(local)) > LeastTowards;
    }

    internal void Halt()
    {
        Position = null;
        Motion = Vector3d.Zero;
        LocalMotion = Vector3d.Zero;
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        if (Position is Vector3d position)
            tag.Put(PositionTag, Save(position));
        tag.Put(MotionTag, Save(Motion));
        tag.Put(LocalMotionTag, Save(LocalMotion));
        tag.PutBoolean(StallTag, Stalls);
        tag.PutBoolean(FirstTag, IsFirstMovement);
        tag.PutBoolean(DisabledTag, IsDisabled);
        tag.Put(DataTag, Data.Copy());
        return tag;
    }

    internal void Load(CompoundTag tag)
    {
        Position = tag.Contains(PositionTag) ? Load(tag, PositionTag) : null;
        Motion = Load(tag, MotionTag);
        LocalMotion = Load(tag, LocalMotionTag);
        Stalls = tag.GetBoolean(StallTag);
        IsFirstMovement = tag.GetBoolean(FirstTag);
        IsDisabled = tag.GetBoolean(DisabledTag);
        Data = tag.GetCompound(DataTag);
    }

    private static ListTag Save(Vector3d vector)
    {
        var list = new ListTag();
        list.Add(new DoubleTag(vector.X));
        list.Add(new DoubleTag(vector.Y));
        list.Add(new DoubleTag(vector.Z));
        return list;
    }

    private static Vector3d Load(CompoundTag tag, string name)
    {
        ListTag list = tag.GetList(name, DoubleTagType);
        return new Vector3d(list.GetDouble(0), list.GetDouble(1), list.GetDouble(2));
    }
}
