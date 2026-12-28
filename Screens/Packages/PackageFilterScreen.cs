using Arc.Api.Client.Networking;
using ArcCreate.Logistics.Filters.Menus;
using ArcCreate.Screens.Filters;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Entities.Players;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens.Packages;

public sealed class PackageFilterScreen : AddressScreen<PackageFilterMenu>
{
    private const SceneSection Typed = FilterSections.Button;
    private const SceneSection Saved = Typed + 1;
    private const SceneSection Clear = Saved + 1;
    private const float RowGap = 10.0f;

    internal PackageFilterScreen(PackageFilterMenu handler, Inventory inventory, string title) : base(handler,
        inventory, title, handler.Address)
    {
        Open();
    }

    protected override float BodyHeight => ButtonHeight * 2.0f + RowGap;
    protected override int OwnSlots => 0;
    protected override SceneSection EndSection => Clear + 1;
    protected override SceneSection AddressSection => Typed;
    protected override SceneSection SavedSection => Saved;
    protected override string AddressPrompt => L10N.GetString("arccreate.filter.package_address");
    protected override string AddressHint => L10N.GetString("arccreate.filter.package_address_hint");
    protected override string MissingAddress => L10N.GetString("arccreate.port.no_address");

    protected override void LayoutBody()
    {
        base.LayoutBody();
        float top = BodyY + ButtonHeight + RowGap;
        StageButton(Clear, ListX, top, ListRight, top + ButtonHeight);
    }

    protected override void DrawBody(MenuPainter painter)
    {
        DrawAddress(painter);
        DrawButton(painter, Clear, L10N.GetString("arccreate.filter.clear"), Address.Length > 0);
    }

    protected override void PressButton(SceneSection section)
    {
        if (section == Clear)
            SetAddress("");
        else
            base.PressButton(section);
    }

    protected override bool IsChoice(SceneSection section)
    {
        return section == Clear ? Address.Length > 0 : base.IsChoice(section);
    }

    protected override void OnAddressChanged()
    {
        ClientPlayNetworking.Send(Minecraft.GetInstance().LocalPlayers[PlayerId].PacketListener,
            FilterPackets.Address, FilterPackets.Write(handler, Address));
    }
}
