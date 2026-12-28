using ArcCreate.Contraptions.Networking;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Decoration.Seats;

public sealed class SeatEntity : Entity
{
    internal const float Width = 0.25f;
    internal const float Height = 0.35f;

    private const double Base = 1.0 / 16.0;
    private const double StandingRise = 0.5;

    public SeatEntity(Level level) : base(level, true)
    {
        SetSize(Width, Height);
        NoPhysics = true;
        BlocksSpawning = false;
    }

    public override ulong GetType() => CreateSeats.SeatType.GetGameType();

    public override void SetPos(double x, double y, double z)
    {
        base.SetPos(x, y, z);
        double half = Width / 2.0;
        double below = Height / 2.0;
        SetBoundingBox(AABB.NewTemp(x - half, y - below, z - half, x + half, y + below, z + half));
    }

    public override void Tick()
    {
        if (Level.IsClientSide)
            return;
        if (HasSeat() && IsVehicle())
            return;
        EjectPassengers();
        Remove();
    }

    public override void PositionRider(Entity passenger)
    {
        if (!HasPassenger(passenger))
            return;
        double height = Height - SeatHeights.GetAttachment(passenger);
        passenger.SetPos(X, Y + Base + height + SeatHeights.Get(passenger), Z);
    }

    public override void OnPassengerTurned(Entity passenger) => passenger.SetYHeadRot(passenger.YRot);

    public override void AddPassenger(Entity passenger)
    {
        base.AddPassenger(passenger);
        if (!Level.IsClientSide)
            RiderPackets.SendRidersOf(this);
    }

    public override void RemovePassenger(Entity passenger)
    {
        base.RemovePassenger(passenger);
        if (!Level.IsClientSide)
            passenger.FjImmediateBroadcastPassengerPacket(this);
        if (passenger is TamableAnimal pet)
            pet.SetSitting(false);
    }

    public override bool GetDismountLocationForPassenger(LivingEntity passenger, ref double x, ref double y,
        ref double z)
    {
        x = X;
        y = HasSeat() ? BoundingBox.MaxY + StandingRise : Y;
        z = Z;
        return true;
    }

    public override void DefineSynchedData()
    {
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
    }

    public override bool IsPickable() => false;

    public override bool IsIgnoringBlockTriggers() => true;

    public override bool UpdateInWaterState() => false;

    public override void DoWaterSplashEffect()
    {
    }

    private bool HasSeat() => Level.GetBlockState(new BlockPos(X, Y, Z)).GetBlock() is SeatBlock;
}
