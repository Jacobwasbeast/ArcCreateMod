using System;
using System.Collections.Generic;
using ArcCreate.Packages;
using ArcCreate.Screens.Filters;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Components.Keyboard;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Platform;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens.Packages;

public abstract class AddressScreen<TMenu> : InventoryPanelScreen<TMenu>, IAddressTyping
    where TMenu : AbstractContainerMenu
{
    private const float TextInset = 12.0f;
    private const float TextDrop = 11.0f;
    private const uint TypingFill = 0xFF1A1A1A;
    private const uint TypingColour = 0xFFFFFFFF;

    private bool _isTyping;

    private protected AddressScreen(TMenu handler, Inventory inventory, string title, string address) : base(handler,
        inventory, title)
    {
        Address = address;
    }

    protected string Address { get; private set; }

    protected abstract SceneSection AddressSection { get; }
    protected abstract string AddressPrompt { get; }
    protected abstract string AddressHint { get; }
    protected abstract string MissingAddress { get; }

    protected abstract void OnAddressChanged();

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
        return section == AddressSection && !_isTyping ? HintText.Make(AddressPrompt, AddressHint) : null;
    }

    private protected void DrawAddress(MenuPainter painter)
    {
        if (_isTyping && KeyboardDock.IsOpen)
            DrawTyping(painter);
        else
            DrawButton(painter, AddressSection, Address.Length == 0
                ? MissingAddress
                : L10N.GetString("arccreate.port.address").Replace("%1$s", Address, StringComparison.Ordinal), true);
    }

    private protected void RequestAddress()
    {
        _isTyping = true;
        if (KeyboardDock.RequestKeyboard(AddressPrompt, Address, (uint)PlayerId, PackageAddress.Longest, TextReturned,
                GetCallbackUniqueId(), KeyboardMode.KeyboardMode0) != 0)
            _isTyping = false;
    }

    private protected void SetAddress(string address)
    {
        Address = address;
        OnAddressChanged();
    }

    void IAddressTyping.TakeText(bool isAccepted)
    {
        _isTyping = false;
        if (!isAccepted)
            return;
        var typed = new char[PackageAddress.Longest + 1];
        KeyboardDock.GetText(typed, PackageAddress.Longest);
        int length = Array.IndexOf(typed, '\0');
        SetAddress(new string(typed, 0, length < 0 ? PackageAddress.Longest : length).Trim());
    }

    private void DrawTyping(MenuPainter painter)
    {
        float bottom = BodyY + ButtonHeight;
        StageWell(painter, ListX, BodyY, ListRight, bottom, TypingFill);
        KeyboardDock.ShowField(painter, StageX(ListX), StageY(BodyY), StageX(ListRight), StageY(bottom));
        float left = StageX(ListX + TextInset);
        KeyboardDock.DrawText(painter, left, StageY(BodyY + TextDrop), StageX(ListRight - TextInset) - left, 1.0f,
            TypingColour, true);
    }

    private static int TextReturned(object context, bool isAccepted)
    {
        ConsoleUIController.Instance.EnterCallbackIdCriticalSection();
        if (ConsoleUIController.Instance.GetSceneFromCallbackId((uint)context) is IAddressTyping screen)
            screen.TakeText(isAccepted);
        ConsoleUIController.Instance.LeaveCallbackIdCriticalSection();
        return 0;
    }
}
