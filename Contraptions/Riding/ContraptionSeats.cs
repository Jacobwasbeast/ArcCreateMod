using System.Collections.Generic;
using Arc.Api.Networking;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Contraptions.Networking;
using ArcCreate.Contraptions.Stabilizing;
using ArcCreate.Decoration.Seats;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Util;

namespace ArcCreate.Contraptions.Riding;

internal sealed class ContraptionSeats
{
    internal const string RidersTag = "Passengers";
    private const string IdTag = "Id";
    private const string SeatTag = "Seat";
    private const int CompoundTagType = 10;
    private const double SeatRise = 1.0 / 8.0;

    private readonly Contraption _contraption;
    private readonly Dictionary<int, BlockPos> _taken = new();
    private readonly Dictionary<string, BlockPos> _expected = new();
    private readonly Dictionary<BlockPos, Entity> _boarding = new();

    internal ContraptionSeats(Contraption contraption)
    {
        _contraption = contraption;
    }

    internal List<BlockPos> FindAll()
    {
        var seats = new List<BlockPos>();
        foreach (MovedBlock block in _contraption.Blocks.Values)
            if (block.State.GetBlock() is SeatBlock)
                seats.Add(block.Pos);
        return seats;
    }

    internal bool Expects(Entity rider) => _expected.ContainsKey(rider.GetUUID());

    internal void Board(BlockPos seat, Entity rider) => _boarding[seat] = rider;

    internal void SeatBoarding()
    {
        foreach ((BlockPos seat, Entity rider) in _boarding)
            if (!rider.Removed)
                Sit(rider, seat);
        _boarding.Clear();
    }

    internal BlockPos? FindSeat(Entity rider) => _taken.TryGetValue(rider.Id, out BlockPos seat) ? seat : null;

    internal Entity FindRider(BlockPos seat)
    {
        List<System.WeakReference<Entity>> riders = _contraption.Entity.GetPassengers();
        for (int i = 0; i < riders.Count; i++)
            if (riders[i].LockRef() is { } rider && _taken.TryGetValue(rider.Id, out BlockPos taken) && taken == seat)
                return rider;
        return null;
    }

    internal void Sit(Entity rider, BlockPos seat)
    {
        if (FindRider(seat) is { } other)
        {
            if (other is Player || rider is not Player)
                return;
            other.StopRiding();
        }

        rider.StartRiding(_contraption.Entity, true);
        if (rider is TamableAnimal pet)
            pet.SetSitting(true);
        _taken[rider.Id] = seat;
        Send(rider);
    }

    internal void Welcome(Entity rider)
    {
        if (!_expected.Remove(rider.GetUUID(), out BlockPos seat))
            return;
        _taken[rider.Id] = seat;
        Send(rider);
    }

    internal void Release(Entity rider)
    {
        if (rider is TamableAnimal pet)
            pet.SetSitting(false);
        if (_taken.Remove(rider.Id))
            Send(rider);
    }

    internal Vector3d? FindPlace(Entity rider)
    {
        if (!_taken.TryGetValue(rider.Id, out BlockPos seat))
            return null;
        double height = rider.BoundingBox.MaxY - rider.BoundingBox.MinY;
        double rise = height + SeatRise - SeatHeights.GetAttachment(rider) - SeatHeights.Get(rider);
        Vector3d place = _contraption.Entity.ToWorld(
            Vector3d.CornerOf(seat) + new Vector3d(0.5, rise, 0.5), 1.0f);
        return place + new Vector3d(0.0, 0.5 - height, 0.0);
    }

    internal void Carry(Entity rider)
    {
        if (rider is StabilizedContraptionEntity part)
            part.Follow(_contraption.Entity);
        else if (FindPlace(rider) is { } place)
            rider.SetPos(place.X, place.Y + SeatHeights.Get(rider) - SeatRise, place.Z);
    }

    internal void CarryAll()
    {
        List<System.WeakReference<Entity>> riders = _contraption.Entity.GetPassengers();
        for (int i = 0; i < riders.Count; i++)
            if (riders[i].LockRef() is { } rider)
                Carry(rider);
    }

    internal void GatherForSaving()
    {
        ContraptionEntity entity = _contraption.Entity;
        foreach (System.WeakReference<Entity> reference in entity.GetPassengers())
        {
            if (reference.LockRef() is not { } rider)
                continue;
            if (rider is StabilizedContraptionEntity part)
            {
                part.MoveForSaving(entity.X, entity.Z);
                continue;
            }

            rider.X = entity.X;
            rider.Z = entity.Z;
        }
    }

    internal void PlaceInWorld(Level level, StructureTransform transform)
    {
        foreach (System.WeakReference<Entity> reference in
                 new List<System.WeakReference<Entity>>(_contraption.Entity.GetPassengers()))
        {
            if (reference.LockRef() is not { } rider || !_taken.TryGetValue(rider.Id, out BlockPos seat))
                continue;
            BlockPos pos = transform.Apply(seat);
            if (level.GetBlockState(pos).GetBlock() is SeatBlock && !SeatBlock.IsTaken(level, pos))
                SeatBlock.Seat(level, pos, rider);
        }
    }

    internal void Save(CompoundTag tag, bool forClients)
    {
        var riders = new ListTag();
        tag.Put(RidersTag, riders);
        if (_contraption.Entity == null)
            return;
        foreach (System.WeakReference<Entity> reference in _contraption.Entity.GetPassengers())
        {
            if (reference.LockRef() is not { } rider || !_taken.TryGetValue(rider.Id, out BlockPos seat))
                continue;
            CompoundTag saved = SaveSeat(seat);
            if (forClients)
                saved.PutInt(IdTag, rider.Id);
            else
                saved.PutString(IdTag, rider.GetUUID());
            riders.Add(saved);
        }
    }

    internal void Load(CompoundTag tag, bool onClient)
    {
        ListTag riders = tag.GetList(RidersTag, CompoundTagType);
        for (int i = 0; i < riders.Size(); i++)
        {
            CompoundTag saved = riders.GetCompound(i);
            BlockPos seat = BlockPos.DecompressBlockPos(saved.GetLong(SeatTag));
            if (onClient)
                _taken[saved.GetInt(IdTag)] = seat;
            else
                _expected[saved.GetString(IdTag)] = seat;
        }
    }

    internal void Write(PacketByteBuf buf)
    {
        buf.WriteVarInt(_taken.Count);
        foreach ((int id, BlockPos seat) in _taken)
        {
            buf.WriteVarInt(id);
            buf.WriteBlockPos(seat);
        }
    }

    internal void Read(PacketByteBuf buf)
    {
        _taken.Clear();
        int count = buf.ReadVarInt();
        for (int i = 0; i < count; i++)
        {
            int id = buf.ReadVarInt();
            _taken[id] = buf.ReadBlockPos();
        }

        CarryAll();
    }

    private void Send(Entity rider)
    {
        ContraptionPackets.SendSeats(_contraption.Entity);
        rider.FjImmediateBroadcastPassengerPacket(_contraption.Entity);
    }

    private static CompoundTag SaveSeat(BlockPos seat)
    {
        var tag = new CompoundTag();
        tag.PutLong(SeatTag, seat.CompressBlockPos());
        return tag;
    }
}
