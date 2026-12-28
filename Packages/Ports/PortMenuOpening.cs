using Arc.Api.Networking;
using Arc.Api.ScreenHandler;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Server.Players;

namespace ArcCreate.Packages.Ports;

internal sealed class PortMenuOpening : IExtendedScreenHandlerFactory
{
    private readonly PortBlockEntity _port;

    internal PortMenuOpening(PortBlockEntity port)
    {
        _port = port;
    }

    public AbstractContainerMenu CreateMenu(int syncId, Inventory inventory, Player player)
    {
        return new PortMenu(inventory, _port);
    }

    public string GetDisplayName()
    {
        return new ItemInstance(_port.Level.GetBlockState(_port.Pos).GetBlock()).GetHoverName();
    }

    public void WriteScreenOpeningData(ServerPlayer player, PacketByteBuf buf) => buf.WriteBlockPos(_port.Pos);
}
