using System;
using System.Collections.Generic;
using Arc.Api.Client.Screen;
using ArcCreate.Equipment.Clipboards;
using ArcCreate.Packages;
using ArcCreate.Screens.Filters;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Components.Keyboard;
using ConsolesForever.Client.Gui.Hud;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens.Packages;

public abstract class AddressScreen<TMenu> : InventoryPanelScreen<TMenu>
    where TMenu : AbstractContainerMenu
{
    private const string SavedKey = "arccreate.address.saved";
    private const float IconSize = 32.0f;
    private const float ItemSize = 16.0f;
    private const float TextInset = 12.0f;
    private const float TextDrop = 11.0f;
    private const uint TypingFill = 0xFF1A1A1A;
    private const uint TypingColour = 0xFFFFFFFF;

    private static readonly HudPainter s_items = new();
    private static readonly ItemInstance s_clipboard = new(CreateClipboards.Clipboard);

    private readonly SavedAddresses _saved;

    private protected AddressScreen(TMenu handler, Inventory inventory, string title, string address) : base(handler,
        inventory, title)
    {
        Address = address;
        _saved = new SavedAddresses(inventory.Player);
    }

    protected string Address { get; private set; }
    private float FieldRight => _saved.HasAny ? ListRight - ButtonHeight - ButtonGap : ListRight;

    protected abstract SceneSection AddressSection { get; }
    protected abstract SceneSection SavedSection { get; }
    protected abstract string AddressKey { get; }
    protected abstract string AddressHint { get; }
    protected abstract string MissingAddress { get; }

    protected abstract void OnAddressChanged();

    public override void HandleInput(int playerId, int action, bool repeat, bool pressed, bool released,
        ref bool handled)
    {
        if (TextPrompt.IsOpen(this))
            handled = true;
        else
            base.HandleInput(playerId, action, repeat, pressed, released, ref handled);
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
        if (TextPrompt.IsOpen(this))
            return null;
        if (section == SavedSection)
            return HintText.Make(L10N.GetString(SavedKey), L10N.GetString(SavedKey + "_hint"));
        return section == AddressSection ? HintText.Make(L10N.GetString(AddressKey), AddressHint) : null;
    }

    protected override void LayoutBody()
    {
        StageButton(AddressSection, ListX, BodyY, FieldRight, BodyY + ButtonHeight);
        if (_saved.HasAny)
            StageButton(SavedSection, ListRight - ButtonHeight, BodyY, ListRight, BodyY + ButtonHeight);
    }

    protected override void PressButton(SceneSection section)
    {
        if (section == AddressSection)
            TextPrompt.Open(this, AddressKey, Address, PackageAddress.Longest, SetAddress);
        else if (section == SavedSection)
            SetAddress(_saved.GetNext(Address));
    }

    protected override bool IsChoice(SceneSection section) => section == AddressSection || section == SavedSection;

    private protected void DrawAddress(MenuPainter painter)
    {
        if (TextPrompt.IsOpen(this))
            DrawTyping(painter);
        else
            DrawButton(painter, AddressSection, Address.Length == 0
                ? MissingAddress
                : L10N.GetString("arccreate.port.address").Replace("%1$s", Address, StringComparison.Ordinal), true);
        if (_saved.HasAny)
            DrawSaved(painter);
    }

    private protected void SetAddress(string address)
    {
        Address = address;
        OnAddressChanged();
    }

    private void DrawTyping(MenuPainter painter)
    {
        float bottom = BodyY + ButtonHeight;
        StageWell(painter, ListX, BodyY, FieldRight, bottom, TypingFill);
        KeyboardDock.ShowField(painter, StageX(ListX), StageY(BodyY), StageX(FieldRight), StageY(bottom));
        float left = StageX(ListX + TextInset);
        KeyboardDock.DrawText(painter, left, StageY(BodyY + TextDrop), StageX(FieldRight - TextInset) - left, 1.0f,
            TypingColour, true);
    }

    private void DrawSaved(MenuPainter painter)
    {
        DrawButton(painter, SavedSection, "", true);
        float size = IconSize * StageScale;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(StageX(ListRight - ButtonHeight * 0.5f) - size * 0.5f,
            StageY(BodyY + ButtonHeight * 0.5f) - size * 0.5f, 0.0f);
        GlStateManager.Scalef(size / ItemSize, size / ItemSize, 1.0f);
        s_items.BeginItems();
        s_items.DrawItem(s_clipboard, 0.0f, 0.0f, 1.0f, false);
        s_items.EndItems();
        GlStateManager.PopMatrix();
    }
}
