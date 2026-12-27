using System.Collections.Generic;
using ArcCreate.Advancements;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Running;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Levels;
using ConsolesForever.Server.Players;

namespace ArcCreate.Trains.Carriages;

internal sealed class CarriageRiders
{
    private const string RidersTag = "Passengers";
    private const string SeatTag = "Seat";
    private const string MobTag = "Data";

    private readonly Carriage _carriage;
    private readonly Dictionary<BlockPos, CompoundTag> _mobs = new();
    private readonly Dictionary<BlockPos, ServerPlayer> _players = new();
    private readonly List<BlockPos> _seated = new();

    internal CarriageRiders(Carriage carriage)
    {
        _carriage = carriage;
    }

    internal bool HasStored => _mobs.Count + _players.Count > 0;

    internal void Refresh(CarriagePresence presence)
    {
        var contraption = (CarriageContraption)presence.Body.Contraption;
        SeatStored(presence, contraption);
        foreach (Entity rider in GetRiders(presence.Body))
            if (contraption.Seats.FindSeat(rider) is { } seat &&
                !presence.Cutoff.Contains(contraption.GetDepth(seat)))
                Store(presence, rider, seat, true);
    }

    internal void Store(CarriagePresence presence, bool isLeaving)
    {
        foreach (Entity rider in GetRiders(presence.Body))
            if (presence.Body.Contraption.Seats.FindSeat(rider) is { } seat)
                Store(presence, rider, seat, isLeaving);
    }

    internal void Save(CompoundTag tag)
    {
        var riders = new ListTag();
        foreach ((BlockPos seat, CompoundTag mob) in _mobs)
            riders.Add(Save(seat, mob));
        foreach (CarriagePresence presence in _carriage.Presences)
        {
            if (presence.Body == null)
                continue;
            foreach (Entity rider in GetRiders(presence.Body))
            {
                var mob = new CompoundTag();
                if (rider is not ServerPlayer && presence.Body.Contraption.Seats.FindSeat(rider) is { } seat &&
                    rider.SaveAsPassenger(mob))
                    riders.Add(Save(seat, mob));
            }
        }

        tag.Put(RidersTag, riders);
    }

    internal void Load(CompoundTag tag)
    {
        ListTag riders = tag.GetList(RidersTag, Tag.TagCompound);
        for (int i = 0; i < riders.Size(); i++)
        {
            CompoundTag rider = riders.GetCompound(i);
            _mobs[BlockPos.DecompressBlockPos(rider.GetLong(SeatTag))] = rider.GetCompound(MobTag);
        }
    }

    private static CompoundTag Save(BlockPos seat, CompoundTag mob)
    {
        var tag = new CompoundTag();
        tag.PutLong(SeatTag, seat.CompressBlockPos());
        tag.Put(MobTag, mob);
        return tag;
    }

    private static List<Entity> GetRiders(Entity body)
    {
        var riders = new List<Entity>();
        foreach (System.WeakReference<Entity> reference in body.GetPassengers())
            if (reference.LockRef() is { } rider)
                riders.Add(rider);
        return riders;
    }

    private void SeatStored(CarriagePresence presence, CarriageContraption contraption)
    {
        if (!HasStored || presence.Place is not { } place)
            return;
        var level = (ServerLevel)presence.Body.Level;
        foreach ((BlockPos seat, CompoundTag mob) in _mobs)
        {
            if (!presence.Cutoff.Contains(contraption.GetDepth(seat)))
                continue;
            _seated.Add(seat);
            if (EntityIO.NewEntity(mob, level) is not { } rider)
                continue;
            rider.MoveTo(place.X, place.Y, place.Z, rider.YRot, rider.XRot);
            level.AddEntity(rider);
            contraption.Seats.Sit(rider, seat);
        }

        foreach (BlockPos seat in _seated)
            _mobs.Remove(seat);
        _seated.Clear();
        SeatPlayers(presence, contraption, level);
    }

    private void SeatPlayers(CarriagePresence presence, CarriageContraption contraption, ServerLevel level)
    {
        foreach ((BlockPos seat, ServerPlayer player) in _players)
        {
            if (!player.Removed && player.Level != level ||
                !presence.Cutoff.Contains(contraption.GetDepth(seat)))
                continue;
            _seated.Add(seat);
            if (!player.Removed)
                contraption.Seats.Sit(player, seat);
        }

        foreach (BlockPos seat in _seated)
            _players.Remove(seat);
        _seated.Clear();
    }

    private void Store(CarriagePresence presence, Entity rider, BlockPos seat, bool isCrossing)
    {
        if (rider is ServerPlayer player)
        {
            player.StopRiding();
            if (isCrossing)
                SendAcross(presence, player, seat);
            return;
        }

        var mob = new CompoundTag();
        if (rider.SaveAsPassenger(mob))
            _mobs[seat] = mob;
        rider.StopRiding();
        rider.Remove();
    }

    private void SendAcross(CarriagePresence presence, ServerPlayer player, BlockPos seat)
    {
        _players[seat] = player;
        foreach (CarriagePresence other in _carriage.Presences)
        {
            if (other == presence || Railway.GetDimension(player.Level) == other.Dimension ||
                (other.Pivot?.Position ?? other.Place) is not { } place)
                continue;
            player.Server.Players.TeleportToDimension(player, other.Dimension, place.X, place.Y, place.Z,
                player.YRot, player.XRot);
            TrainAdvancements.Portal.AwardTo(player);
            return;
        }
    }
}
