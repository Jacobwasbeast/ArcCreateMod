using ArcCreate.Contraptions.Geometry;
using ArcCreate.Kinetics;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions;

public abstract class OrientedContraptionEntity : ContraptionEntity
{
    private const string FacingTag = "InitialOrientation";
    private const string YawTag = "Yaw";
    private const string PitchTag = "Pitch";
    private const int SpareTicks = 10;
    private static readonly Vector3d s_anchorOffset = new(0.5, 0.0, 0.5);

    private int _sparing = SpareTicks;

    protected OrientedContraptionEntity(Level level) : base(level)
    {
    }

    internal override Vector3d Anchor => base.Anchor - s_anchorOffset;
    internal override Vector3d PreviousAnchor => base.PreviousAnchor - s_anchorOffset;
    internal override float StalledAngle => Yaw;
    internal bool IsSparing => _sparing > 0;
    internal Direction Facing { get; private set; } = Direction.South;
    internal float InitialYaw => Facing.ToYRot();
    internal override ContraptionRotation Rotation => Pitch != 0.0f && Yaw != 0.0f
        ? ContraptionRotation.Compose(0.0, InitialYaw, Pitch, -Yaw)
        : ContraptionRotation.Compose(0.0, InitialYaw - Yaw, Pitch, 0.0);
    internal float Yaw { get; private protected set; }
    protected float Pitch { get; set; }
    protected float PreviousYaw { get; set; }
    protected float PreviousPitch { get; set; }

    public override void Tick()
    {
        if (_sparing > 0)
            _sparing--;
        base.Tick();
    }

    internal void SpareNearby() => _sparing = SpareTicks;

    internal float GetTurn(float partialTicks) => -Angles.Between(PreviousYaw, Yaw, partialTicks);

    internal float GetPitch(float partialTicks) => Angles.Between(PreviousPitch, Pitch, partialTicks);

    internal override float GetTurnAround(DirectionAxis axis, float partialTicks)
    {
        if (axis == DirectionAxis.Y)
            return InitialYaw + GetTurn(partialTicks);
        double towardsTilt = Vector3d.StepOf(AxisMath.Positive(axis)).Rotate(InitialYaw, DirectionAxis.Y).Z;
        return (float)towardsTilt * GetPitch(partialTicks);
    }

    internal override Vector3d ApplyRotation(Vector3d local, float partialTicks)
    {
        return local.Rotate(InitialYaw, DirectionAxis.Y).Rotate(GetPitch(partialTicks), DirectionAxis.Z)
            .Rotate(GetTurn(partialTicks), DirectionAxis.Y);
    }

    internal override Vector3d ReverseRotation(Vector3d world, float partialTicks)
    {
        return world.Rotate(-GetTurn(partialTicks), DirectionAxis.Y)
            .Rotate(-GetPitch(partialTicks), DirectionAxis.Z).Rotate(-InitialYaw, DirectionAxis.Y);
    }

    public override void LerpTo(double x, double y, double z, float yRot, float xRot, int steps, bool teleport)
    {
    }

    protected void StartFacing(Direction facing)
    {
        Facing = facing;
        Yaw = facing.ToYRot();
        ForgetTurn();
    }

    protected void ForgetTurn()
    {
        PreviousYaw = Yaw;
        PreviousPitch = Pitch;
    }

    protected override StructureTransform CreateTransform()
    {
        return new StructureTransform((Anchor + Vector3d.Half).ToBlockPos(), DirectionAxis.Y, InitialYaw - Yaw);
    }

    internal override void SaveMoved(CompoundTag tag, bool forClients)
    {
        base.SaveMoved(tag, forClients);
        tag.PutByte(FacingTag, (byte)Facing.Data2D);
        tag.PutFloat(YawTag, Yaw);
        tag.PutFloat(PitchTag, Pitch);
    }

    internal override void LoadMoved(CompoundTag tag)
    {
        Facing = Direction.From2DDataValue(tag.GetByte(FacingTag));
        Yaw = tag.GetFloat(YawTag);
        Pitch = tag.GetFloat(PitchTag);
        ForgetTurn();
        base.LoadMoved(tag);
    }
}
