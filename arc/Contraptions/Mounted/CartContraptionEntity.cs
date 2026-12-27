using System;
using System.Collections.Generic;
using ArcCreate.Carts;
using ArcCreate.Carts.Couplings;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Contraptions.Interactions;
using ArcCreate.Kinetics;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Vehicles;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Mounted;

public sealed class CartContraptionEntity : ContraptionEntity
{
    private const string FacingTag = "InitialOrientation";
    private const string YawTag = "Yaw";
    private const string PitchTag = "Pitch";
    private const string FarCartTag = "OnCoupling";
    private const float FastestTurn = 12.0f;
    private const float TurnWidth = 6.0f;
    private const float LeastTurn = 1.0f;

    private static readonly Vector3d s_anchorOffset = new(0.5, 0.0, 0.5);

    private Direction _facing = Direction.South;
    private float _yaw;
    private float _previousYaw;
    private float _targetYaw;
    private float _pitch;
    private float _previousPitch;
    private bool _hasCartStorage;

    public CartContraptionEntity(Level level) : base(level)
    {
        FjDerivedCtorCalls();
    }

    internal CartContraptionEntity(Level level, Contraption contraption, Direction facing) : this(level)
    {
        _facing = facing;
        Face(facing.ToYRot());
        SetContraption(contraption);
    }

    internal override Vector3d Anchor => base.Anchor - s_anchorOffset;
    internal override Vector3d PreviousAnchor => base.PreviousAnchor - s_anchorOffset;
    internal override float StalledAngle => _yaw;
    internal Direction Facing => _facing;
    internal string FarCartId { get; private set; }
    internal float InitialYaw => _facing.ToYRot();

    internal override ContraptionRotation Rotation => _pitch != 0.0f && _yaw != 0.0f
        ? ContraptionRotation.Compose(0.0, InitialYaw, _pitch, -_yaw)
        : ContraptionRotation.Compose(0.0, InitialYaw - _yaw, _pitch, 0.0);

    internal static CartContraptionEntity FindOn(Minecart cart)
    {
        List<System.WeakReference<Entity>> passengers = cart.GetPassengers();
        return passengers.Count == 0 ? null : passengers[0].LockRef() as CartContraptionEntity;
    }

    internal static CartContraptionEntity FindMoving(Minecart cart)
    {
        if (FindOn(cart) is { } entity)
            return entity;
        CartLinks links = CoupledCarts.FindLinks(cart);
        if (links is not { IsOnContraption: true })
            return null;
        Minecart other = CoupledCarts.FindNext(cart, links.Leading is { IsContraption: true });
        return other == null ? null : FindOn(other);
    }

    public override ulong GetType() => CreateMounted.EntityType.GetGameType();

    internal void SpanTo(Minecart farCart) => FarCartId = farCart.GetUUID();

    internal Minecart FindFarCart()
    {
        return Level.IsClientSide ? CartPartner.Find(this) :
            FarCartId == null ? null : CoupledCarts.Find(Level, FarCartId);
    }

    internal void Face(float yaw)
    {
        _yaw = yaw;
        _previousYaw = yaw;
        _targetYaw = yaw;
    }

    internal float GetTurn(float partialTicks) => -Angles.Between(_previousYaw, _yaw, partialTicks);

    internal float GetPitch(float partialTicks) => Angles.Between(_previousPitch, _pitch, partialTicks);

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

    internal override MovedInteraction FindInteraction(MovedBlock block, Player player)
    {
        return base.FindInteraction(block, player) ?? CartPickup.Find(this, player);
    }

    internal override void FollowServer(Vector3d position, float angle) => _yaw = angle;

    internal override bool CanCollideWith(Entity entity) => entity is not Minecart && base.CanCollideWith(entity);

    protected override void TickContraption()
    {
        if (GetVehicle() is not Minecart cart || Contraption is not CartContraption contraption)
            return;
        Minecart farCart = FindFarCart();
        if (!Level.IsClientSide)
        {
            CartPartner.Show(this, farCart);
            if (FarCartId != null && farCart == null)
                return;
            BorrowStorage(cart, farCart);
        }

        bool isTurning = farCart == null ? Turn(cart, contraption.Turning) : Span(cart, farCart);
        if (!isTurning || contraption.Turning != CartTurning.FollowAndPause)
            TickActors();
        if (Level.IsClientSide || Removed)
            return;
        CartHolds.SetStalled(cart, IsStalled);
        if (IsStalled)
            return;
        CartFuel.Drive(cart, Contraption.Storage.Fuel);
        CartFuel.Drive(farCart, Contraption.Storage.Fuel);
    }

    private void BorrowStorage(Minecart cart, Minecart farCart)
    {
        if (_hasCartStorage)
            return;
        _hasCartStorage = true;
        if (cart is IContainer container)
            Contraption.Storage.Borrow(container);
        if (farCart is IContainer farContainer)
            Contraption.Storage.Borrow(farContainer);
    }

    private bool Span(Minecart cart, Minecart farCart)
    {
        _previousYaw = _yaw;
        _previousPitch = _pitch;
        Vector3d span = CartHeading.PositionOf(farCart) - CartHeading.PositionOf(cart);
        _yaw = (float)CartHeading.GetAngle(span);
        _pitch = (float)CartHeading.GetClimb(span);
        return false;
    }

    private bool Turn(Minecart cart, CartTurning turning)
    {
        _previousYaw = _yaw;
        if (IsStalled || turning == CartTurning.Locked)
            return false;
        Vector3d heading = CartHeading.Find(cart);
        if (heading != Vector3d.Zero)
            _targetYaw = CartHeading.GetYaw(heading);
        _yaw = Angles.Wrap(_yaw);
        _previousYaw = _yaw;
        float width = (float)(BoundingBox.MaxX - BoundingBox.MinX);
        float fastest = (float)heading.Length * FastestTurn / Math.Max(1.0f, width / TurnWidth);
        float hint = Angles.Shortest(_yaw, CartHeading.GetYaw(CartHeading.GetMoved(cart)));
        _yaw += Math.Clamp(Angles.ShortestTowards(_yaw, _targetYaw, hint), -fastest, fastest);
        if (Math.Abs(Angles.Shortest(_yaw, _targetYaw)) >= LeastTurn)
            return true;
        _yaw = _targetYaw;
        return false;
    }

    protected override StructureTransform CreateTransform()
    {
        return new StructureTransform((Anchor + Vector3d.Half).ToBlockPos(), DirectionAxis.Y, InitialYaw - _yaw);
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
        tag.PutByte(FacingTag, (byte)_facing.Data2D);
        tag.PutFloat(YawTag, _yaw);
        tag.PutFloat(PitchTag, _pitch);
        if (FarCartId != null)
            tag.PutString(FarCartTag, FarCartId);
    }

    internal override void LoadMoved(CompoundTag tag)
    {
        _facing = Direction.From2DDataValue(tag.GetByte(FacingTag));
        Face(tag.GetFloat(YawTag));
        _pitch = tag.GetFloat(PitchTag);
        _previousPitch = _pitch;
        FarCartId = tag.Contains(FarCartTag) ? tag.GetString(FarCartTag) : null;
        base.LoadMoved(tag);
    }
}
