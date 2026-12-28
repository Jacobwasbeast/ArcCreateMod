using System;
using System.Collections.Generic;
using Arc.Api.Networking;
using ArcCreate.Advancements;
using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Contraptions.Interactions;
using ArcCreate.Trains.Driving;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Relocation;
using ArcCreate.Trains.Running;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Decoration;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Levels;

namespace ArcCreate.Trains.Carriages;

public sealed class CarriageEntity : OrientedContraptionEntity
{
    private const string TrainTag = "TrainId";
    private const string IndexTag = "CarriageIndex";
    private const string ReportTag = "Report";
    private const double DegreesPerRadian = 180.0 / Math.PI;
    private const float HalfTurn = 180.0f;
    private const float QuarterTurn = 90.0f;
    private const float LeastTilt = 1.0E-5f;
    private const double RiderRange = 32.0;
    private const double LookAhead = 16.0;
    private const float FacingShare = 0.4f;
    private const double LongTrip = 5000.0;

    private readonly Dictionary<int, Vector3d> _boardedAt = new();

    private long _trainId;
    private int _index;
    private CarriageReport _report;
    private int _reportedAt;
    private CarriageApproach _approach;
    private bool _hasMoved;
    private bool _isResting;

    public CarriageEntity(Level level) : base(level)
    {
        FjDerivedCtorCalls();
    }

    internal CarriageEntity(ServerLevel level, Carriage carriage, CarriageContraption contraption) : this(level)
    {
        StartFacing(contraption.Rear.GetClockWise());
        Carriage = carriage;
        _trainId = carriage.Train.Id;
        _index = carriage.Index;
        SetContraption(contraption);
    }

    internal Carriage Carriage { get; private set; }
    internal bool IsScheduled => Carriage?.Train.IsScheduled == true;
    internal bool IsShown => !Level.IsClientSide || _hasMoved;

    internal bool IsStraight
    {
        get
        {
            float turn = Math.Abs(Yaw % QuarterTurn);
            return Math.Abs(Pitch) < LeastTilt && (turn < LeastTilt || QuarterTurn - turn < LeastTilt);
        }
    }

    protected override bool AllowsActors =>
        Level.IsClientSide || Contraption is CarriageContraption contraption && contraption.Cutoff == PortalCutoff.None;

    public override ulong GetType() => CreateCarriages.EntityType.GetGameType();

    public override bool Save(CompoundTag entityTag) => false;

    internal void Show(CarriageReport report)
    {
        if (_reportedAt == TickCount && report.IsSameAs(_report))
            return;
        _reportedAt = TickCount;
        _report = report;
        _approach?.Aim(report);
    }

    internal void Align(CarriagePresence presence)
    {
        if (presence.Place is not { } place || presence.FrontAnchor is not { } front ||
            presence.BackAnchor is not { } back)
            return;
        PreviousYaw = Yaw;
        PreviousPitch = Pitch;
        Vector3d along = front - back;
        if (!Level.IsClientSide && !StartMove(place + along.Normalize() * LookAhead))
            return;
        SetPos(place.X, place.Y, place.Z);
        Yaw = (float)(Math.Atan2(along.Z, along.X) * DegreesPerRadian) + HalfTurn;
        Pitch = -(float)(Math.Atan2(along.Y, Math.Sqrt(along.X * along.X + along.Z * along.Z)) * DegreesPerRadian);
        if (_hasMoved)
            return;
        XOld = X;
        YOld = Y;
        ZOld = Z;
        ForgetTurn();
        ResetPrevious();
        _hasMoved = !Level.IsClientSide;
    }

    internal DriverSides FindDrivers()
    {
        if (Contraption is not CarriageContraption contraption)
            return default;
        DriverSides sides = contraption.BurnerSides;
        List<System.WeakReference<Entity>> riders = GetPassengers();
        for (int i = 0; i < riders.Count; i++)
            if (FindDriverSeat(contraption, riders[i].LockRef()) is { } seat)
                sides |= contraption.GetDriverSides(seat);
        return sides;
    }

    public override void AddPassenger(Entity passenger)
    {
        base.AddPassenger(passenger);
        if (!Level.IsClientSide && passenger is Player)
            _boardedAt[passenger.Id] = new Vector3d(passenger.X, passenger.Y, passenger.Z);
    }

    public override void RemovePassenger(Entity passenger)
    {
        base.RemovePassenger(passenger);
        if (passenger is Player player && _boardedAt.Remove(player.Id, out Vector3d start) &&
            (new Vector3d(X, Y, Z) - start).LengthSquared >= LongTrip * LongTrip)
            TrainAdvancements.LongTravel.AwardTo(player);
    }

    internal void AwardCrash()
    {
        List<System.WeakReference<Entity>> riders = GetPassengers();
        for (int i = 0; i < riders.Count; i++)
            if (riders[i].LockRef() is Player player && !TrainDrivers.IsDriving(player))
                TrainAdvancements.Crash.AwardTo(player);
    }

    internal override MovedInteraction FindInteraction(MovedBlock block, Player player)
    {
        return RelocationInteraction.Find(player) ?? base.FindInteraction(block, player);
    }

    internal override Vector3d Strike(Entity entity, Vector3d motion, Vector3d ridden)
    {
        return TrainImpact.Strike(this, entity, motion, ridden);
    }

    internal override void ShareSwitch(ItemInstance filter, bool isOn)
    {
        if (Carriage == null || filter.GetItem() is not BlockItem item || item.Block is not DoorBlock)
            return;
        foreach (Carriage carriage in Carriage.Train.Carriages)
            if (carriage != Carriage)
                carriage.Body?.Contraption.Switches.Follow(filter, isOn);
    }

    internal int CountPlayers()
    {
        int count = 0;
        List<System.WeakReference<Entity>> riders = GetPassengers();
        for (int i = 0; i < riders.Count; i++)
            if (riders[i].LockRef() is Player)
                count++;
        return count;
    }

    internal override void ChangeBlock(BlockPos local, BlockState state)
    {
        if (Carriage == null)
            return;
        foreach (CarriagePresence presence in Carriage.Presences)
            presence.Body?.ChangeOwnBlock(local, state);
    }

    internal override void FollowServer(Vector3d position, float angle)
    {
    }

    public override void Tick()
    {
        base.Tick();
        if (!Removed && Contraption is CarriageContraption contraption)
            TurnDrivers(contraption);
    }

    public override void Remove()
    {
        if (Level.IsClientSide && FindPresence() is { } presence && presence.Body == this)
        {
            presence.Body = null;
            presence.IsPlaced = false;
        }
        base.Remove();
    }

    internal override void SaveMoved(CompoundTag tag, bool forClients)
    {
        base.SaveMoved(tag, forClients);
        tag.PutLong(TrainTag, _trainId);
        tag.PutInt(IndexTag, _index);
        if (!forClients || FindPresence() is not { } presence ||
            CarriageReport.Of(Carriage, presence) is not { } report)
            return;
        PacketByteBuf buffer = PacketByteBufs.Create();
        report.Write(buffer);
        tag.PutByteArray(ReportTag, buffer.GetWrittenBytes());
    }

    internal override void LoadMoved(CompoundTag tag)
    {
        base.LoadMoved(tag);
        _trainId = tag.GetLong(TrainTag);
        _index = tag.GetInt(IndexTag);
        if (tag.Contains(ReportTag) && _report == null)
            _report = CarriageReport.Read(PacketByteBufs.Create().WriteBytes(tag.GetByteArray(ReportTag)));
    }

    protected override void StartStep()
    {
        if (Level.IsClientSide)
            base.StartStep();
    }

    protected override void TickContraption()
    {
        if (Level.IsClientSide)
            TickOnClient();
        else
            TickOnServer();
    }

    private void TickOnServer()
    {
        if (Carriage == null || Carriage.Train.Railway.Trains.Find(_trainId) != Carriage.Train)
        {
            Remove();
            return;
        }
        TickActors();
        Carriage.IsStalled = IsStalled;
        if (Removed || TickCount % CarriagePackets.Interval != 0 || FindPresence() is not { } presence ||
            CarriageReport.Of(Carriage, presence) is not { } report)
            return;
        bool isRepeated = report.IsSameAs(_report);
        if (isRepeated && _isResting)
            return;
        _isResting = isRepeated;
        _report = report;
        CarriagePackets.Send(this, report);
    }

    private void TickOnClient()
    {
        if (Railway.Client.Trains.Find(_trainId) is not { } train || _index >= train.Carriages.Count)
            return;
        CarriagePresence presence = train.Carriages[_index].GetPresence(Railway.GetDimension(Level));
        if (presence.Body != this)
            Join(train.Carriages[_index], presence);
        TickActors();
        if (!presence.IsPlaced && _report != null)
            _approach.Aim(_report);
        if (!presence.IsPlaced)
            return;
        _approach.Step();
        if (!train.IsDerailed)
            CarriageAnchors.Update(Carriage);
        Align(presence);
        RollWheels();
    }

    private void Join(Carriage carriage, CarriagePresence presence)
    {
        Carriage = carriage;
        presence.Body = this;
        presence.IsPlaced = false;
        presence.ClearPivot();
        _approach = new CarriageApproach(carriage, presence);
        presence.ApplyCutoff();
    }

    private void RollWheels()
    {
        double distance = 0.0;
        if (_hasMoved)
        {
            Vector3d moved = Moved;
            distance = moved.Length * -Math.Sign(moved.Rotate(Yaw, DirectionAxis.Y).X);
        }
        int dimension = Railway.GetDimension(Level);
        Carriage.LeadingBogey.Roll(distance, Yaw, Carriage.Train.IsDerailed, dimension, !_hasMoved);
        if (Carriage.HasTwoBogeys)
            Carriage.TrailingBogey.Roll(distance, Yaw, Carriage.Train.IsDerailed, dimension, !_hasMoved);
        _hasMoved = true;
    }

    private bool StartMove(Vector3d ahead)
    {
        Train train = Carriage.Train;
        if (CarriesPlayer() && !ActiveChunks.Contains((ServerLevel)Level, ahead))
        {
            train.Waiting = Carriage;
            return false;
        }
        if (train.Waiting == Carriage)
            train.Waiting = null;
        ResetPrevious();
        return true;
    }

    private bool CarriesPlayer()
    {
        List<System.WeakReference<Entity>> riders = GetPassengers();
        for (int i = 0; i < riders.Count; i++)
            if (riders[i].LockRef() is Player player && player.DistanceToSqr(this) <= RiderRange * RiderRange)
                return true;
        return false;
    }

    private CarriagePresence FindPresence() => Carriage?.FindPresence(Railway.GetDimension(Level));

    private void ChangeOwnBlock(BlockPos local, BlockState state) => base.ChangeBlock(local, state);

    private static BlockPos? FindDriverSeat(CarriageContraption contraption, Entity rider)
    {
        return rider is not (null or Player) && contraption.Seats.FindSeat(rider) is { } seat &&
               contraption.GetDriverSides(seat).IsAny
            ? seat
            : null;
    }

    private void TurnDrivers(CarriageContraption contraption)
    {
        List<System.WeakReference<Entity>> riders = GetPassengers();
        for (int i = 0; i < riders.Count; i++)
            if (riders[i].LockRef() is LivingEntity rider and not ArmorStand &&
                FindDriverSeat(contraption, rider) != null)
                TurnDriver(rider);
    }

    private void TurnDriver(LivingEntity rider)
    {
        Vector3d motion = GetMotionAt(new Vector3d(rider.X, rider.Y + rider.GetEyeHeight(), rider.Z));
        if (motion.LengthSquared < LeastTilt * LeastTilt)
            return;
        float ahead = -(float)(Math.Atan2(motion.X, motion.Z) * DegreesPerRadian);
        rider.YRot = Angles.Between(rider.YRot, ahead, FacingShare);
        if (!Level.IsClientSide)
            return;
        rider.XRot = 0.0f;
        rider.YBodyRot = rider.YRot;
        rider.YHeadRot = rider.YRot;
    }
}
