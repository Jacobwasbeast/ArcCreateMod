using System;
using System.Collections.Generic;
using Arc.Api.Client.Networking;
using ArcCreate.Packages;
using ArcCreate.Packages.Ports;
using ArcCreate.Screens.Filters;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Components.Keyboard;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Platform;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens.Packages;

public sealed class PortScreen : InventoryPanelScreen<PortMenu>
{
    private const string Prefix = "create.gui.package_port.";
    private const SceneSection Boxes = FilterSections.Ghosts;
    private const SceneSection Address = Boxes + 1;
    private const SceneSection Receives = Address + 1;
    private const int Columns = 9;
    private const int Rows = PortInventory.Slots / Columns;
    private const float RowGap = 10.0f;
    private const float SlotDrop = ButtonHeight + RowGap;
    private const float ReceivesDrop = SlotDrop + Rows * StageSlot + RowGap;

    private const float TextInset = 12.0f;
    private const float TextDrop = 11.0f;
    private const uint TypingFill = 0xFF1A1A1A;
    private const uint TypingColour = 0xFFFFFFFF;

    private string _address;
    private bool _receives;
    private bool _isTyping;

    internal PortScreen(PortMenu handler, Inventory inventory, string title) : base(handler, inventory, title)
    {
        _address = handler.Port.Address;
        _receives = handler.Port.AcceptsBoxes;
        Open();
    }

    protected override float BodyHeight => ReceivesDrop + ButtonHeight;
    protected override int OwnSlots => PortMenu.InventoryStart;
    protected override SceneSection EndSection => Receives + 1;

    private bool HasTarget => handler.Port.Target != null;

    public override void HandleInput(int playerId, int action, bool repeat, bool pressed, bool released,
        ref bool handled)
    {
        if (_isTyping)
            handled = true;
        else
            base.HandleInput(playerId, action, repeat, pressed, released, ref handled);
    }

    public override void HandleDestroy()
    {
        KeyboardDock.Destroy(GetCallbackUniqueId());
        base.HandleDestroy();
    }

    public override uint OverrideTooltips(SceneSection section, ItemInstance slotItem, bool carriedIsItem,
        bool slotIsItem, bool carriedSameAsSlot, int slotSpace, ref ToolTipItem buttonA, ref ToolTipItem buttonX,
        ref ToolTipItem buttonY, ref ToolTipItem buttonRT, ref ToolTipItem buttonBack, ref ToolTipItem buttonLB,
        ref ToolTipItem buttonRB)
    {
        if (IsChoice(section))
            buttonA = ToolTipItem.Select;
        return 0;
    }

    public override List<HtmlString> GetSectionHoverText(SceneSection section)
    {
        return section == Address && !_isTyping
            ? HintText.Make(L10N.GetString(Prefix + "catch_packages"),
                L10N.GetString(Prefix + "catch_packages_empty") + ". " +
                L10N.GetString(Prefix + "catch_packages_wildcard") + ".")
            : null;
    }

    protected override void LayoutBody()
    {
        StageButton(Address, ListX, BodyY, ListRight, BodyY + ButtonHeight);
        StageSlots(Boxes, ListX, BodyY + SlotDrop, Columns, Rows, StageSlot);
        float top = BodyY + ReceivesDrop;
        StageButton(Receives, ListX, top, ListRight, top + ButtonHeight);
    }

    protected override void DrawBody(MenuPainter painter)
    {
        if (_isTyping && KeyboardDock.IsOpen)
            DrawTyping(painter);
        else
            DrawButton(painter, Address, _address.Length == 0
                ? L10N.GetString("arccreate.port.no_address")
                : L10N.GetString("arccreate.port.address").Replace("%1$s", _address, StringComparison.Ordinal), true);
        DrawSection(painter, Boxes);
        DrawButton(painter, Receives, L10N.GetString(Prefix + (!HasTarget ? "not_targeting_anything" :
            _receives ? "send_and_receive" : "send_only")), HasTarget);
    }

    protected override void PressButton(SceneSection section)
    {
        if (section == Address)
        {
            RequestAddress();
        }
        else if (section == Receives && HasTarget)
        {
            _receives = !_receives;
            SendSettings();
        }
    }

    protected override bool IsChoice(SceneSection section) => section == Address || section == Receives && HasTarget;

    private void DrawTyping(MenuPainter painter)
    {
        float bottom = BodyY + ButtonHeight;
        StageWell(painter, ListX, BodyY, ListRight, bottom, TypingFill);
        KeyboardDock.ShowField(painter, StageX(ListX), StageY(BodyY), StageX(ListRight), StageY(bottom));
        float left = StageX(ListX + TextInset);
        KeyboardDock.DrawText(painter, left, StageY(BodyY + TextDrop), StageX(ListRight - TextInset) - left, 1.0f,
            TypingColour, true);
    }

    private void RequestAddress()
    {
        _isTyping = true;
        if (KeyboardDock.RequestKeyboard(L10N.GetString(Prefix + "catch_packages"), _address, (uint)PlayerId,
                PackageAddress.Longest, TextReturned, GetCallbackUniqueId(), KeyboardMode.KeyboardMode0) != 0)
            _isTyping = false;
    }

    private void TakeText(bool isAccepted)
    {
        _isTyping = false;
        if (!isAccepted)
            return;
        var typed = new char[PackageAddress.Longest + 1];
        KeyboardDock.GetText(typed, PackageAddress.Longest);
        int length = Array.IndexOf(typed, '\0');
        _address = new string(typed, 0, length < 0 ? PackageAddress.Longest : length).Trim();
        SendSettings();
    }

    private void SendSettings()
    {
        ClientPlayNetworking.Send(Minecraft.GetInstance().LocalPlayers[PlayerId].PacketListener, PortPackets.Settings,
            PortPackets.WriteSettings(handler.Port.Pos, _address, _receives));
    }

    private static int TextReturned(object context, bool isAccepted)
    {
        ConsoleUIController.Instance.EnterCallbackIdCriticalSection();
        if (ConsoleUIController.Instance.GetSceneFromCallbackId((uint)context) is PortScreen screen)
            screen.TakeText(isAccepted);
        ConsoleUIController.Instance.LeaveCallbackIdCriticalSection();
        return 0;
    }
}
