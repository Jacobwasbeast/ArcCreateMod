using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Bearings;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Kinetics;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions;

public sealed class ControlledContraptionEntity : ContraptionEntity
{
    private const string ControllerTag = "ControllerRelative";
    private const string AxisTag = "Axis";
    private const string AngleTag = "Angle";
    private const int StillInterval = 20;
    private const double FullTurn = 360.0;

    private BlockPos? _controller;
    private float _angle;
    private float _previousAngle;
    private float _turned;

    public ControlledContraptionEntity(Level level) : base(level)
    {
        FjDerivedCtorCalls();
    }

    internal ControlledContraptionEntity(Level level, BlockPos controller, Contraption contraption) : this(level)
    {
        _controller = controller;
        SetContraption(contraption);
    }

    internal DirectionAxis Axis { get; set; }

    internal float Angle
    {
        get => _angle;
        set
        {
            _angle = value;
            CarryRiders();
        }
    }

    internal override float StalledAngle => Angle;
    internal override ContraptionRotation Rotation => ContraptionRotation.Around(Axis, Angle);

    public override ulong GetType() => CreateContraptions.ControlledType.GetGameType();

    public override void SetPos(double x, double y, double z)
    {
        base.SetPos(x, y, z);
        CarryRiders();
    }

    private void CarryRiders()
    {
        if (Contraption != null && Level.IsClientSide)
            Contraption.Seats.CarryAll();
    }

    internal void Halt()
    {
        Xd = 0.0;
        Yd = 0.0;
        Zd = 0.0;
    }

    internal float GetAngle(float partialTicks)
    {
        return partialTicks == 1.0f
            ? Angle
            : _previousAngle + Angles.Shortest(_previousAngle, Angle) * partialTicks;
    }

    internal override float GetTurnAround(DirectionAxis axis, float partialTicks)
    {
        return axis == Axis ? GetAngle(partialTicks) : 0.0f;
    }

    internal override Vector3d ApplyRotation(Vector3d local, float partialTicks)
    {
        return local.Rotate(GetAngle(partialTicks), Axis);
    }

    internal override Vector3d ReverseRotation(Vector3d world, float partialTicks)
    {
        return world.Rotate(-GetAngle(partialTicks), Axis);
    }

    internal override void FollowServer(Vector3d position, float angle)
    {
        SetPos(position.X, position.Y, position.Z);
        ResetPrevious();
        Angle = angle;
        _previousAngle = angle;
    }

    internal override Vector3d GetMotionAt(Vector3d world)
    {
        return Axis == null ? new Vector3d(Xd, Yd, Zd) : base.GetMotionAt(world);
    }

    protected override void TickContraption()
    {
        _turned = Angle - _previousAngle;
        _previousAngle = Angle;
        TickActors();
        if (Removed || _controller is not BlockPos pos || !Level.HasChunkAt(pos))
            return;
        if (Level.GetBlockEntity(pos) is IContraptionController controller)
        {
            if (!controller.IsAttachedTo(this))
                controller.Attach(this);
        }
        else if (!Level.IsClientSide)
        {
            Remove();
        }
    }

    protected override bool VisitsNewCell(ActorContext actor, Vector3d position, BlockPos cell)
    {
        if (base.VisitsNewCell(actor, position, cell))
            return true;
        if (Contraption is not BearingContraption bearing || !IsOnAxis(actor, bearing.Facing))
            return false;
        actor.Motion = Vector3d.StepOf(bearing.Facing) * (_turned / FullTurn);
        actor.LocalMotion = actor.Motion;
        int left = actor.Data.GetInt(ActorContext.StillTimerTag);
        actor.Data.PutInt(ActorContext.StillTimerTag, left > 0 ? left - 1 : StillInterval);
        return left <= 0;
    }

    private static bool IsOnAxis(ActorContext actor, Direction facing)
    {
        Vector3d along = Vector3d.StepOf(facing);
        Vector3d reach = actor.Behaviour.GetReach(actor);
        BlockPos pos = actor.Block.Pos;
        return (reach - along * reach.Dot(along)).LengthSquared == 0.0 &&
               AxisMath.Distance(pos) == System.Math.Abs(AxisMath.Along(facing.Axis, pos));
    }

    protected override StructureTransform CreateTransform()
    {
        return new StructureTransform((Anchor + Vector3d.Half).ToBlockPos(), Axis, Angle);
    }

    protected override void OnStalled()
    {
        if (_controller is BlockPos pos && Level.HasChunkAt(pos) &&
            Level.GetBlockEntity(pos) is IContraptionController controller)
            controller.OnStalled();
    }

    public override void LerpTo(double x, double y, double z, float yRot, float xRot, int steps, bool teleport)
    {
    }

    internal override void SaveMoved(CompoundTag tag, bool forClients)
    {
        base.SaveMoved(tag, forClients);
        if (_controller is BlockPos controller)
            tag.PutLong(ControllerTag, (controller - Position.ToBlockPos()).CompressBlockPos());
        tag.PutByte(AxisTag, (byte)(Axis == null ? DirectionAxis.Values.Length : (int)Axis.Id));
        tag.PutFloat(AngleTag, Angle);
    }

    internal override void LoadMoved(CompoundTag tag)
    {
        if (tag.Contains(ControllerTag))
            _controller = Position.ToBlockPos() + BlockPos.DecompressBlockPos(tag.GetLong(ControllerTag));
        int axis = tag.GetByte(AxisTag);
        Axis = axis < DirectionAxis.Values.Length ? DirectionAxis.Values[axis] : null;
        Angle = tag.GetFloat(AngleTag);
        _previousAngle = Angle;
        base.LoadMoved(tag);
    }
}
