using Arc.Api.Networking;
using Arc.Api.ScreenHandler;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Server.Players;

namespace ArcCreate.Logistics.Filters.Menus;

internal sealed class FilterOpening : IExtendedScreenHandlerFactory
{
    private readonly FilterItem _item;
    private readonly ItemInstance _filter;

    internal FilterOpening(FilterItem item, ItemInstance filter)
    {
        _item = item;
        _filter = filter;
    }

    public AbstractContainerMenu CreateMenu(int syncId, Inventory inventory, Player player)
    {
        return _item.MakeMenu(inventory, _filter);
    }

    public string GetDisplayName() => _filter.GetHoverName();

    public void WriteScreenOpeningData(ServerPlayer player, PacketByteBuf buf) => buf.WriteItemStack(_filter);
}
