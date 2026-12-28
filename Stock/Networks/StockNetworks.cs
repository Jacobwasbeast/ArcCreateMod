using System.Collections.Generic;
using Arc.Api.Event.Lifecycle;
using Arc.Api.Saving;
using Arc.Api.World;
using ConsolesForever.Entities.Players;
using ConsolesForever.Nbt;
using ConsolesForever.Server;

namespace ArcCreate.Stock.Networks;

internal sealed class StockNetworks : VersionedSavedData
{
    private const string File = "create_logistics";
    private const string NetworksTag = "LogisticsNetworks";
    private const int CompoundTagType = 10;

    private static StockNetworks s_current;

    private readonly Dictionary<long, StockNetwork> _networks = new();

    private StockNetworks(string id) : base(id)
    {
    }

    protected override int Version => 1;

    internal static void Register()
    {
        ServerTickEvents.EndServerTick.Register(server =>
        {
            Open(server);
            s_current.Tick();
            StockSummaries.Tick();
        });
        ServerLifecycleEvents.ServerStopped.Register(server =>
        {
            s_current = null;
            StockSummaries.Clear();
            PresentLinks.Clear();
        });
    }

    internal static StockNetwork Find(long id) => s_current?._networks.GetValueOrDefault(id);

    internal static bool MayUse(long id, Player player)
    {
        return Find(id) is not { IsLocked: true } network || network.IsOwnedBy(player);
    }

    internal static bool MayManage(long id, Player player) => Find(id)?.IsOwnedBy(player) != false;

    internal static void Add(long id, LinkPlace link, string owner)
    {
        Open(MinecraftServer.Instance);
        if (!s_current._networks.TryGetValue(id, out StockNetwork network))
            s_current._networks.Add(id, network = new StockNetwork(s_current, id));
        network.Add(link, owner);
    }

    internal static void Remove(long id, LinkPlace link)
    {
        if (Find(id) is not { } network)
            return;
        network.Remove(link);
        if (network.IsUnused)
            s_current._networks.Remove(id);
    }

    protected override void Read(CompoundTag tag)
    {
        ListTag list = tag.GetList(NetworksTag, CompoundTagType);
        for (int i = 0; i < list.Size(); i++)
        {
            StockNetwork network = StockNetwork.Load(this, list.GetCompound(i));
            _networks[network.Id] = network;
        }
    }

    protected override void Write(CompoundTag tag)
    {
        var list = new ListTag();
        foreach (StockNetwork network in _networks.Values)
            list.Add(network.Save());
        tag.Put(NetworksTag, list);
    }

    private static void Open(MinecraftServer server)
    {
        s_current ??= PersistentStateManager.GetOrCreate(server.GetLevel(0), File, id => new StockNetworks(id));
    }

    private void Tick()
    {
        foreach (StockNetwork network in _networks.Values)
            network.Promises.Tick();
    }
}
