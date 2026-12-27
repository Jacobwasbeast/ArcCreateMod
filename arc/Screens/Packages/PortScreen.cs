using Arc.Api.Client.Networking;
using ArcCreate.Packages.Ports;
using ArcCreate.Screens.Filters;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Entities.Players;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens.Packages;

public sealed class PortScreen : AddressScreen<PortMenu>
{
    private const string Prefix = "create.gui.package_port.";
    private const SceneSection Boxes = FilterSections.Ghosts;
    private const SceneSection Typed = Boxes + 1;
    private const SceneSection Saved = Typed + 1;
    private const SceneSection Receives = Saved + 1;
    private const int Columns = 9;
    private const int Rows = PortInventory.Slots / Columns;
    private const float RowGap = 10.0f;
    private const float SlotDrop = ButtonHeight + RowGap;
    private const float ReceivesDrop = SlotDrop + Rows * StageSlot + RowGap;

    private bool _receives;

    internal PortScreen(PortMenu handler, Inventory inventory, string title) : base(handler, inventory, title,
        handler.Port.Address)
    {
        _receives = handler.Port.AcceptsBoxes;
        Open();
    }

    protected override float BodyHeight => ReceivesDrop + ButtonHeight;
    protected override int OwnSlots => PortMenu.InventoryStart;
    protected override SceneSection EndSection => Receives + 1;
    protected override SceneSection AddressSection => Typed;
    protected override SceneSection SavedSection => Saved;
    protected override string AddressPrompt => L10N.GetString(Prefix + "catch_packages");
    protected override string AddressHint => L10N.GetString(Prefix + "catch_packages_empty") + ". " +
                                             L10N.GetString(Prefix + "catch_packages_wildcard") + ".";
    protected override string MissingAddress => L10N.GetString("arccreate.port.no_address");

    private bool HasTarget => handler.Port.Target != null;

    protected override void LayoutBody()
    {
        base.LayoutBody();
        StageSlots(Boxes, ListX, BodyY + SlotDrop, Columns, Rows, StageSlot);
        float top = BodyY + ReceivesDrop;
        StageButton(Receives, ListX, top, ListRight, top + ButtonHeight);
    }

    protected override void DrawBody(MenuPainter painter)
    {
        DrawAddress(painter);
        DrawSection(painter, Boxes);
        DrawButton(painter, Receives, L10N.GetString(Prefix + (!HasTarget ? "not_targeting_anything" :
            _receives ? "send_and_receive" : "send_only")), HasTarget);
    }

    protected override void PressButton(SceneSection section)
    {
        if (section != Receives)
        {
            base.PressButton(section);
        }
        else if (HasTarget)
        {
            _receives = !_receives;
            SendSettings();
        }
    }

    protected override bool IsChoice(SceneSection section)
    {
        return section == Receives ? HasTarget : base.IsChoice(section);
    }

    protected override void OnAddressChanged() => SendSettings();

    private void SendSettings()
    {
        ClientPlayNetworking.Send(Minecraft.GetInstance().LocalPlayers[PlayerId].PacketListener, PortPackets.Settings,
            PortPackets.WriteSettings(handler.Port.Pos, Address, _receives));
    }
}
