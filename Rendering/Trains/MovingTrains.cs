using System.Collections.Generic;
using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Networking;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Sounds;
using ConsolesForever.Client;

namespace ArcCreate.Rendering.Trains;

internal static class MovingTrains
{
    private static readonly Dictionary<long, MovingTrain> s_trains = new();
    private static readonly List<long> s_gone = new();

    internal static void Register()
    {
        ClientTickEvents.StartClientTick.Register(Tick);
        ClientPlayConnectionEvents.Disconnect.Register((handler, client) =>
        {
            foreach (MovingTrain train in s_trains.Values)
                train.Stop();
            s_trains.Clear();
        });
        ClientPlayNetworking.RegisterGlobalReceiver(WhistlePackets.Channel, (client, handler, buffer, sender) =>
        {
            long id = buffer.ReadLong();
            bool isHeld = buffer.ReadBoolean();
            if (ClientRailway.IsMain(client, handler) && s_trains.TryGetValue(id, out MovingTrain train))
                train.Whistle.Hold(isHeld);
        });
    }

    private static void Tick(Minecraft game)
    {
        if (game.AppPaused)
            return;
        RailwayTrains trains = Railway.Client.Trains;
        foreach (Train train in trains.All)
        {
            if (!s_trains.TryGetValue(train.Id, out MovingTrain moving) || moving.Train != train)
            {
                if (!MovingTrain.IsShown(train))
                    continue;
                moving?.Stop();
                s_trains[train.Id] = moving = new MovingTrain(train);
            }

            moving.Tick();
        }

        foreach ((long id, MovingTrain moving) in s_trains)
            if (trains.Find(id) != moving.Train || !MovingTrain.IsShown(moving.Train))
                s_gone.Add(id);
        foreach (long id in s_gone)
        {
            s_trains[id].Stop();
            s_trains.Remove(id);
        }

        s_gone.Clear();
    }
}
