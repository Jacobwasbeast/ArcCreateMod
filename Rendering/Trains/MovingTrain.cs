using System;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Carriages;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Running;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;

namespace ArcCreate.Rendering.Trains;

internal sealed class MovingTrain
{
    private const float FullPressure = 10.0f;
    private const float PressureStep = 0.5f;

    private readonly CarriageEffects[] _carriages;
    private readonly TrainVoice _voice;

    internal MovingTrain(Train train)
    {
        Train = train;
        _carriages = new CarriageEffects[train.Carriages.Count];
        for (int i = 0; i < _carriages.Length; i++)
            _carriages[i] = new CarriageEffects(this, train.Carriages[i]);
        _voice = new TrainVoice(this);
        Whistle = new WhistleVoice(train);
    }

    internal Train Train { get; }
    internal WhistleVoice Whistle { get; }
    internal float Pressure { get; private set; }
    internal float PressureShare => Pressure / FullPressure;

    internal static bool IsShown(Train train)
    {
        foreach (Carriage carriage in train.Carriages)
            if (carriage.Body != null)
                return true;
        return false;
    }

    internal void Tick()
    {
        if (FindNearest() is not { } listener)
            return;
        float speed = (float)listener.Body.Moved.Length;
        if (_voice.HasArrived)
            Pressure *= 0.5f;
        Pressure = Math.Min(Pressure + Math.Min(PressureStep, speed / FullPressure), FullPressure);
        foreach (CarriageEffects carriage in _carriages)
            carriage.Tick();
        _voice.Tick(listener);
        Whistle.Tick(listener);
    }

    internal void Stop()
    {
        _voice.Stop();
        Whistle.Stop();
    }

    private TrainListener? FindNearest()
    {
        TrainListener? nearest = null;
        foreach (MultiplayerLocalPlayer player in Minecraft.GetInstance().LocalPlayers)
        {
            if (player?.Level == null)
                continue;
            int dimension = Railway.GetDimension(player.Level);
            foreach (Carriage carriage in Train.Carriages)
            {
                if (carriage.FindPresence(dimension) is not { Body: { } body, IsPlaced: true } presence)
                    continue;
                nearest = Choose(nearest, player, body, presence.LeadingAnchor);
                nearest = Choose(nearest, player, body, presence.TrailingAnchor);
            }
        }

        return nearest;
    }

    private static TrainListener? Choose(TrainListener? nearest, LocalPlayer player, CarriageEntity body,
        Vector3d? place)
    {
        if (place is not { } found)
            return nearest;
        var listener = new TrainListener(player, body, found);
        return nearest is { } other && other.Distance <= listener.Distance ? nearest : listener;
    }
}
