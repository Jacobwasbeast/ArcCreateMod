using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Stabilizing;

public sealed class StabilizedContraptionEntity : ContraptionEntity
{
    private const string TurnTag = "Turn";
    private const int LongestWait = 20;

    private float _turn;
    private float _previousTurn;
    private int _waitTicks;
    private bool _hasJoined;
    private Vector3d? _placeBeforeSaving;

    public StabilizedContraptionEntity(Level level) : base(level)
    {
        FjDerivedCtorCalls();
    }

    internal StabilizedContraptionEntity(Level level, StabilizedContraption contraption) : this(level)
    {
        SetPos(contraption.Anchor.X, contraption.Anchor.Y, contraption.Anchor.Z);
        SetContraption(contraption);
    }

    internal BlockPos Place => Stabilized.Place;
    internal override float StalledAngle => _turn;
    internal override ContraptionRotation Rotation => ContraptionRotation.Around(DirectionAxis.Y, _turn);

    private StabilizedContraption Stabilized => (StabilizedContraption)Contraption;

    public override ulong GetType() => CreateStabilizing.EntityType.GetGameType();

    internal float GetTurn(float partialTicks) => Angles.Between(_previousTurn, _turn, partialTicks);

    internal override Vector3d ApplyRotation(Vector3d local, float partialTicks)
    {
        return local.Rotate(GetTurn(partialTicks), DirectionAxis.Y);
    }

    internal override Vector3d ReverseRotation(Vector3d world, float partialTicks)
    {
        return world.Rotate(-GetTurn(partialTicks), DirectionAxis.Y);
    }

    internal override void FollowServer(Vector3d position, float angle) => _turn = angle;

    internal void Follow(ContraptionEntity parent)
    {
        if (Contraption == null)
            return;
        Vector3d corner = parent.ToWorld(Vector3d.CentreOf(Place), 1.0f) - Vector3d.Half;
        SetPos(corner.X, corner.Y, corner.Z);
    }

    internal void MoveForSaving(double x, double z)
    {
        _placeBeforeSaving ??= Position;
        X = x;
        Z = z;
    }

    public override void Tick()
    {
        if (_placeBeforeSaving is { } place)
        {
            _placeBeforeSaving = null;
            SetPos(place.X, place.Y, place.Z);
        }
        else if (!_hasJoined && Contraption != null && GetVehicle() is ContraptionEntity parent)
        {
            _hasJoined = true;
            Follow(parent);
        }

        base.Tick();
    }

    protected override void TickContraption()
    {
        _previousTurn = _turn;
        if (GetVehicle() is ContraptionEntity parent)
        {
            _waitTicks = 0;
            if (Stabilized.Facing.Axis != DirectionAxis.Y)
                _turn = parent.GetTurnAround(DirectionAxis.Y, 1.0f);
        }
        else if (!Level.IsClientSide && ++_waitTicks > LongestWait)
        {
            Disassemble();
            return;
        }

        TickActors();
    }

    internal void PlaceAt(BlockPos pos)
    {
        SetPos(pos.X, pos.Y, pos.Z);
        Disassemble();
    }

    protected override StructureTransform CreateTransform()
    {
        return new StructureTransform((Anchor + Vector3d.Half).ToBlockPos(), DirectionAxis.Y, _turn);
    }

    public override void StopRiding()
    {
        if (!Level.IsClientSide && !Removed && GetVehicle() != null)
            Disassemble();
        base.StopRiding();
    }

    public override void LerpTo(double x, double y, double z, float yRot, float xRot, int steps, bool teleport)
    {
    }

    internal override void SaveMoved(CompoundTag tag, bool forClients)
    {
        base.SaveMoved(tag, forClients);
        tag.PutFloat(TurnTag, _turn);
    }

    internal override void LoadMoved(CompoundTag tag)
    {
        _turn = tag.GetFloat(TurnTag);
        _previousTurn = _turn;
        base.LoadMoved(tag);
    }
}
