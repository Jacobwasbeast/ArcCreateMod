using System;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Contraptions.Linear;
using ArcCreate.Contraptions.Networking;
using ArcCreate.Kinetics;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Gantries;

public sealed class GantryContraptionEntity : ContraptionEntity
{
    private const string AlongTag = "GantryAxis";
    private const int StartTicks = 2;
    private const int SendInterval = 3;
    private const double ErrorDecay = 0.75;
    private const double ErrorShare = 0.5;

    private readonly TurnLimit _limit = new();
    private Direction _along = Direction.North;
    private float _speed;
    private double _error;

    public GantryContraptionEntity(Level level) : base(level)
    {
        FjDerivedCtorCalls();
    }

    internal GantryContraptionEntity(Level level, Contraption contraption, Direction along) : this(level)
    {
        _along = along;
        SetContraption(contraption);
    }

    internal override float StalledAngle => 0.0f;
    internal override ContraptionRotation Rotation => ContraptionRotation.Around(null, 0.0);
    private double Coordinate => Vector3d.StepOf(AxisMath.Positive(_along.Axis)).Dot(Anchor);

    public override ulong GetType() => CreateContraptions.GantryType.GetGameType();

    internal void Follow(GantryShaftBlockEntity shaft) => _limit.Follow(shaft, TurnUnit.Blocks);

    internal override Vector3d ApplyRotation(Vector3d local, float partialTicks) => local;

    internal override Vector3d ReverseRotation(Vector3d world, float partialTicks) => world;

    internal override void FollowServer(Vector3d position, float angle)
    {
        SetPos(position.X, position.Y, position.Z);
        ResetPrevious();
        _error = 0.0;
    }

    internal void FollowServer(double coordinate, float speed, float limit)
    {
        _speed = speed;
        _error = coordinate - Coordinate;
        _limit.Left = limit;
    }

    protected override void TickContraption()
    {
        if (Contraption is not GantryContraption contraption)
            return;
        float before = _speed;
        if (Level.IsClientSide)
            _error *= ErrorDecay;
        if (!FollowShaft(contraption))
        {
            Halt();
            return;
        }

        TickActors();
        if (Removed)
            return;
        if (Move(contraption) && !Level.IsClientSide)
        {
            Disassemble();
            return;
        }

        if (before != 0.0f && Math.Sign(before) != Math.Sign(_speed))
            Contraption.StopActors();
        if (!Level.IsClientSide && (before != _speed || TickCount % SendInterval == 0))
            ContraptionPackets.SendGantry(this, Coordinate, _speed, _limit.Left);
    }

    private bool FollowShaft(GantryContraption contraption)
    {
        Vector3d centre = Anchor + Vector3d.Half;
        BlockPos pos = centre.ToBlockPos().Relative(contraption.Facing.GetOpposite());
        if (!Level.HasChunkAt(pos))
            return false;
        if (Level.GetBlockEntity(pos) is not GantryShaftBlockEntity shaft ||
            !GantryShaftBlock.IsShaft(shaft.GetState()) || shaft.GetState().GetValue(GantryShaftBlock.Powered) ||
            shaft.CarriageSpeed == 0.0f)
            return Stop();
        Direction along = FacingKineticBlock.FacingOf(shaft.GetState());
        float speed = _limit.Clamp(shaft.CarriageSpeed);
        if (IsPastCentre(centre, along, speed) && !shaft.CanMoveCarriage)
            return Stop();
        if (!Level.IsClientSide)
            _speed = speed;
        SetMotion(along);
        return true;
    }

    private static bool IsPastCentre(Vector3d centre, Direction along, float speed)
    {
        double step = Vector3d.StepOf(along).Dot(centre);
        double middle = Vector3d.StepOf(along).Dot(Vector3d.CentreOf(centre.ToBlockPos()));
        return speed != 0.0f && (step + speed - middle) * speed > 0.0;
    }

    private bool Stop()
    {
        Halt();
        if (!Level.IsClientSide)
            Disassemble();
        return false;
    }

    private void SetMotion(Direction along)
    {
        double moved = _speed;
        if (Level.IsClientSide)
            moved += _error * ErrorShare * (AxisMath.IsPositive(along) ? 1.0 : -1.0);
        Vector3d motion = Vector3d.StepOf(along) * _limit.Clamp((float)moved);
        Xd = motion.X;
        Yd = motion.Y;
        Zd = motion.Z;
    }

    private void Halt()
    {
        Xd = 0.0;
        Yd = 0.0;
        Zd = 0.0;
    }

    private bool Move(GantryContraption contraption)
    {
        double moved = Xd + Yd + Zd;
        if (moved == 0.0)
            return false;
        Direction towards = Direction.Get(moved > 0.0 ? AxisDirection.Positive : AxisDirection.Negative, _along.Axis);
        if (PathCheck.IsBlocked(this, contraption, towards))
        {
            Halt();
            return true;
        }

        if (IsStalled || TickCount <= StartTicks)
            return false;
        SetPos(X + Xd, Y + Yd, Z + Zd);
        _limit.Use((float)moved);
        return false;
    }

    protected override StructureTransform CreateTransform()
    {
        return new StructureTransform((Anchor + Vector3d.Half).ToBlockPos(), null, 0.0f);
    }

    public override void LerpTo(double x, double y, double z, float yRot, float xRot, int steps, bool teleport)
    {
    }

    internal override void SaveMoved(CompoundTag tag, bool forClients)
    {
        base.SaveMoved(tag, forClients);
        tag.PutByte(AlongTag, (byte)_along.Data3D);
        _limit.Save(tag);
    }

    internal override void LoadMoved(CompoundTag tag)
    {
        _along = Direction.From3DDataValue(tag.GetByte(AlongTag));
        _limit.Load(tag);
        base.LoadMoved(tag);
    }
}
