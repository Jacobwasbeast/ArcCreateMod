using System;
using System.Collections.Generic;
using ArcCreate.Carts;
using ArcCreate.Carts.Couplings;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Contraptions.Interactions;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Vehicles;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Mounted;

public sealed class CartContraptionEntity : OrientedContraptionEntity
{
    private const string FarCartTag = "OnCoupling";
    private const float FastestTurn = 12.0f;
    private const float TurnWidth = 6.0f;
    private const float LeastTurn = 1.0f;

    private float _targetYaw;
    private bool _hasCartStorage;

    public CartContraptionEntity(Level level) : base(level)
    {
        FjDerivedCtorCalls();
    }

    internal CartContraptionEntity(Level level, Contraption contraption, Direction facing) : this(level)
    {
        StartFacing(facing);
        _targetYaw = Yaw;
        SetContraption(contraption);
    }

    internal string FarCartId { get; private set; }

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
        Yaw = yaw;
        PreviousYaw = yaw;
        _targetYaw = yaw;
    }

    internal override MovedInteraction FindInteraction(MovedBlock block, Player player)
    {
        return base.FindInteraction(block, player) ?? CartPickup.Find(this, player);
    }

    internal override void FollowServer(Vector3d position, float angle) => Yaw = angle;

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
        PreviousYaw = Yaw;
        PreviousPitch = Pitch;
        Vector3d span = CartHeading.PositionOf(farCart) - CartHeading.PositionOf(cart);
        Yaw = (float)CartHeading.GetAngle(span);
        Pitch = (float)CartHeading.GetClimb(span);
        return false;
    }

    private bool Turn(Minecart cart, CartTurning turning)
    {
        PreviousYaw = Yaw;
        if (IsStalled || turning == CartTurning.Locked)
            return false;
        Vector3d heading = CartHeading.Find(cart);
        if (heading != Vector3d.Zero)
            _targetYaw = CartHeading.GetYaw(heading);
        Yaw = Angles.Wrap(Yaw);
        PreviousYaw = Yaw;
        float width = (float)(BoundingBox.MaxX - BoundingBox.MinX);
        float fastest = (float)heading.Length * FastestTurn / Math.Max(1.0f, width / TurnWidth);
        float hint = Angles.Shortest(Yaw, CartHeading.GetYaw(CartHeading.GetMoved(cart)));
        Yaw += Math.Clamp(Angles.ShortestTowards(Yaw, _targetYaw, hint), -fastest, fastest);
        if (Math.Abs(Angles.Shortest(Yaw, _targetYaw)) >= LeastTurn)
            return true;
        Yaw = _targetYaw;
        return false;
    }

    public override void StopRiding()
    {
        if (!Level.IsClientSide && !Removed && GetVehicle() != null)
            Disassemble();
        base.StopRiding();
    }

    internal override void SaveMoved(CompoundTag tag, bool forClients)
    {
        base.SaveMoved(tag, forClients);
        if (FarCartId != null)
            tag.PutString(FarCartTag, FarCartId);
    }

    internal override void LoadMoved(CompoundTag tag)
    {
        FarCartId = tag.Contains(FarCartTag) ? tag.GetString(FarCartTag) : null;
        base.LoadMoved(tag);
        _targetYaw = Yaw;
    }
}
