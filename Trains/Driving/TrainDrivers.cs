using System;
using System.Collections.Generic;
using ArcCreate.Advancements;
using ArcCreate.Trains.Carriages;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Sounds;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Server.Players;

namespace ArcCreate.Trains.Driving;

internal static class TrainDrivers
{
    private const double LeastThrottle = 1.0 / 18.0;

    private static readonly List<TrainDriver> s_drivers = new();

    internal static void Toggle(ServerPlayer player, CarriageEntity body, BlockPos controls)
    {
        TrainDriver current = Find(body);
        if (current != null)
            Stop(current);
        if (current?.Player == player)
            return;
        if (Find(player) is { } other)
            Stop(other);
        if (body.Carriage is not { Train.IsDerailed: false } carriage)
            return;
        carriage.Train.TakeControl();
        s_drivers.Add(new TrainDriver(player, body, controls));
        DrivePackets.SendStart(player, body.Id, controls);
    }

    internal static void Press(ServerPlayer player, int buttons) => Find(player)?.Hold(buttons);

    internal static void Leave(ServerPlayer player)
    {
        if (Find(player) is { } driver)
            s_drivers.Remove(driver);
    }

    internal static void SetThrottle(ServerPlayer player, float throttle)
    {
        if (Find(player)?.Body.Carriage is { } carriage && !float.IsNaN(throttle))
            carriage.Train.Engine.Throttle = Math.Clamp(throttle, LeastThrottle, 1.0);
    }

    internal static void Whistle(ServerPlayer player, bool isHeld)
    {
        if (Find(player)?.Body.Carriage is not { } carriage || TrainWhistle.Find(carriage.Train) == null)
            return;
        WhistlePackets.Send(carriage.Train, isHeld);
        if (isHeld)
            TrainAdvancements.Whistle.AwardTo(player);
    }

    internal static void Tick()
    {
        for (int i = s_drivers.Count - 1; i >= 0; i--)
            if (!s_drivers[i].Drive())
                Stop(s_drivers[i]);
    }

    internal static void Clear() => s_drivers.Clear();

    internal static bool IsDriving(Player player)
    {
        return player is ServerPlayer driver && Find(driver) != null;
    }

    internal static void AwardRedSignal(Train train)
    {
        foreach (TrainDriver driver in s_drivers)
            if (driver.Body.Carriage?.Train == train)
                TrainAdvancements.RedSignal.AwardTo(driver.Player);
    }

    internal static void AwardBackwardsCrash(Train train)
    {
        foreach (TrainDriver driver in s_drivers)
            if (driver.IsBacking && driver.Body.Carriage?.Train == train)
                TrainAdvancements.BackwardsCrash.AwardTo(driver.Player);
    }

    internal static void AwardRoadkill(Train train)
    {
        foreach (TrainDriver driver in s_drivers)
            if (driver.Body.Carriage?.Train == train)
                TrainAdvancements.Roadkill.AwardTo(driver.Player);
    }

    private static void Stop(TrainDriver driver)
    {
        s_drivers.Remove(driver);
        DrivePackets.SendStop(driver.Player);
    }

    private static TrainDriver Find(ServerPlayer player)
    {
        foreach (TrainDriver driver in s_drivers)
            if (driver.Player == player)
                return driver;
        return null;
    }

    private static TrainDriver Find(CarriageEntity body)
    {
        foreach (TrainDriver driver in s_drivers)
            if (driver.Body == body)
                return driver;
        return null;
    }
}
