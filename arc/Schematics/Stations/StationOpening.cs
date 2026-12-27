using Arc.Api.Networking;
using Arc.Api.ScreenHandler;
using ConsolesForever.Entities.Players;
using ConsolesForever.Menus;
using ConsolesForever.Server.Players;
using ConsolesForever.Util.Text;

namespace ArcCreate.Schematics.Stations;

internal sealed class StationOpening : IExtendedScreenHandlerFactory
{
    private readonly StationBlockEntity _station;

    internal StationOpening(StationBlockEntity station)
    {
        _station = station;
    }

    public AbstractContainerMenu CreateMenu(int syncId, Inventory inventory, Player player)
    {
        return _station.MakeMenu(inventory);
    }

    public string GetDisplayName() => L10N.GetString(_station.GetName());

    public void WriteScreenOpeningData(ServerPlayer player, PacketByteBuf buf) => buf.WriteBlockPos(_station.Pos);
}
