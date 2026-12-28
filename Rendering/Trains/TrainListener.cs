using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Carriages;
using ConsolesForever.Client.Players;

namespace ArcCreate.Rendering.Trains;

internal readonly struct TrainListener
{
    internal TrainListener(LocalPlayer player, CarriageEntity body, Vector3d place)
    {
        Player = player;
        Body = body;
        Place = place;
        Towards = place - new Vector3d(player.X, player.Y + player.GetEyeHeight(), player.Z);
        Distance = Towards.Length;
    }

    internal LocalPlayer Player { get; }
    internal CarriageEntity Body { get; }
    internal Vector3d Place { get; }
    internal Vector3d Towards { get; }
    internal double Distance { get; }
}
