using Arc.Api.Networking;
using Arc.Api.ScreenHandler;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Server.Players;

namespace ArcCreate.Redstone.Controllers;

internal sealed class ControllerMenuOpening : IExtendedScreenHandlerFactory
{
    private readonly ItemInstance _controller;

    internal ControllerMenuOpening(ItemInstance controller)
    {
        _controller = controller;
    }

    public AbstractContainerMenu CreateMenu(int syncId, Inventory inventory, Player player)
    {
        return new ControllerMenu(inventory, _controller);
    }

    public string GetDisplayName() => _controller.GetHoverName();

    public void WriteScreenOpeningData(ServerPlayer player, PacketByteBuf buf) => buf.WriteItemStack(_controller);
}
