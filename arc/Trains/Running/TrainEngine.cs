using System;
using System.Collections.Generic;
using ArcCreate.Logistics;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Running;

internal sealed class TrainEngine
{
    private const string SpeedTag = "Speed";
    private const string TargetTag = "TargetSpeed";
    private const string ThrottleTag = "Throttle";
    private const string StallTag = "SpeedBeforeStall";
    private const string FuelTag = "Fuel";
    private const double TicksPerSecond = 20.0;
    private const double Tolerance = 1.0E-5;
    private const double DerailedDrag = 3.0;
    private static readonly TrainPace s_unpowered = new(28.0, 14.0, 3.0);
    private static readonly TrainPace s_powered = new(40.0, 20.0, 3.0);

    internal double Speed { get; set; }
    internal double TargetSpeed { get; set; }
    internal double Throttle { get; set; } = 1.0;
    internal int FuelTicks { get; private set; }
    internal double? SpeedBeforeStall { get; private set; }
    internal double TopSpeed => Pace.Top / TicksPerSecond;
    internal double TopTurnSpeed => Pace.Turning / TicksPerSecond;
    internal double Acceleration => Pace.Acceleration / (TicksPerSecond * TicksPerSecond);
    internal double BrakingDistance => Speed * Speed / (2.0 * Acceleration);
    private TrainPace Pace => FuelTicks > 0 ? s_powered : s_unpowered;

    internal void Approach(double strength)
    {
        double change = Acceleration * strength;
        Speed = Speed < TargetSpeed ? Math.Min(Speed + change, TargetSpeed) : Math.Max(Speed - change, TargetSpeed);
    }

    internal void Coast()
    {
        Speed = Speed > 0.0 ? Math.Max(Speed - Acceleration, 0.0) : Math.Min(Speed + Acceleration, 0.0);
    }

    internal void Drag()
    {
        Speed /= DerailedDrag;
        if (Math.Abs(Speed) < Tolerance)
            Speed = 0.0;
    }

    internal void Stall()
    {
        SpeedBeforeStall ??= Speed;
        Speed = 0.0;
    }

    internal void Resume()
    {
        if (SpeedBeforeStall is not { } before)
            return;
        Speed = Math.Clamp(before, -1.0, 1.0);
        SpeedBeforeStall = null;
    }

    internal void ForgetStall() => SpeedBeforeStall = null;

    internal void Burn(IReadOnlyList<Carriage> carriages)
    {
        if (FuelTicks > 0)
        {
            FuelTicks--;
            return;
        }

        for (int i = 0; i < carriages.Count; i++)
        {
            Carriage carriage = carriages[Speed < 0.0 ? carriages.Count - 1 - i : i];
            if (carriage.Contraption?.Storage.Fuel is not { PartCount: > 0 } fuel)
                continue;
            ItemInstance taken = ItemStorages.Take(fuel, 1, false, IsFuel);
            if (taken.IsEmpty())
                continue;
            FuelTicks += FurnaceBlockEntity.GetBurnDuration(taken);
            if (taken.GetItem().CraftingRemainingItem is { } left)
                ItemStorages.Insert(fuel, new ItemInstance(left), false, out _);
            return;
        }
    }

    internal void Save(CompoundTag tag)
    {
        tag.PutDouble(SpeedTag, Speed);
        tag.PutDouble(TargetTag, TargetSpeed);
        tag.PutDouble(ThrottleTag, Throttle);
        tag.PutInt(FuelTag, FuelTicks);
        if (SpeedBeforeStall is { } before)
            tag.PutDouble(StallTag, before);
    }

    internal void Load(CompoundTag tag)
    {
        Speed = tag.GetDouble(SpeedTag);
        TargetSpeed = tag.GetDouble(TargetTag);
        Throttle = tag.GetDouble(ThrottleTag);
        FuelTicks = tag.GetInt(FuelTag);
        SpeedBeforeStall = tag.Contains(StallTag) ? tag.GetDouble(StallTag) : null;
    }

    private static bool IsFuel(ItemInstance stack) => FurnaceBlockEntity.GetBurnDuration(stack) > 0;
}
