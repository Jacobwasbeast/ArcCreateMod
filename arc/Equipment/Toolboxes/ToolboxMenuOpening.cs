using Arc.Api.Networking;
using Arc.Api.ScreenHandler;
using ConsolesForever.Entities.Players;
using ConsolesForever.Menus;
using ConsolesForever.Server.Players;

namespace ArcCreate.Equipment.Toolboxes;

internal sealed class ToolboxMenuOpening : IExtendedScreenHandlerFactory
{
    private readonly ToolboxBlockEntity _toolbox;

    internal ToolboxMenuOpening(ToolboxBlockEntity toolbox)
    {
        _toolbox = toolbox;
    }

    public AbstractContainerMenu CreateMenu(int syncId, Inventory inventory, Player player)
    {
        return new ToolboxMenu(inventory, _toolbox);
    }

    public string GetDisplayName() => _toolbox.DisplayName;

    public void WriteScreenOpeningData(ServerPlayer player, PacketByteBuf buf) => buf.WriteBlockPos(_toolbox.Pos);
}
