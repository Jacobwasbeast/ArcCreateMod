using Arc.Api.Event.Lifecycle;
using Arc.Api.Networking;
using Arc.Api.World;
using ConsolesForever.Server.Levels;
using ConsolesForever.Server.Players;

namespace ArcCreate.Trains.Graph;

internal static class CreateRailway
{
    private const int Overworld = 0;

    internal static void Register()
    {
        ServerWorldEvents.Load.Register((server, world) =>
        {
            if (Railway.GetDimension(world) == Overworld)
                Railway.Server = Load(world);
        });
        ServerLifecycleEvents.ServerStopped.Register(server => Railway.Server = null);
        ServerTickEvents.EndServerTick.Register(server => Railway.Server?.Tick(server));
        ServerPlayConnectionEvents.Join.Register((handler, sender, server) => Welcome(handler.Player));
    }

    private static Railway Load(ServerLevel world)
    {
        return PersistentStateManager.GetOrCreate(world, RailwayData.FileName, id => new RailwayData(id)).Railway;
    }

    private static void Welcome(ServerPlayer player)
    {
        if (Railway.Server is not { } railway)
            return;
        railway.Feed.Send(player.Server);
        RailwayFeed.SendAll(railway, player);
    }
}
