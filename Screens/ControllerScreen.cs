using System;
using System.Collections.Generic;
using Arc.Api.Client.Screen;
using ArcCreate.Inputs;
using ArcCreate.Redstone.Controllers;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Packs;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens;

public sealed class ControllerScreen : HandledScreen<ControllerMenu>
{
    private const int Columns = 3;
    private const float PanelX0 = 424.0f;
    private const float PanelY0 = 136.0f;
    private const float PanelX1 = 855.0f;
    private const float PanelY1 = 572.0f;
    private const float PanelSlide = 50.0f;
    private const float ListX = 450.0f;
    private const float ListRight = 828.0f;
    private const float TitleY = 155.0f;
    private const float ClearX = 738.0f;
    private const float ClearY0 = 150.0f;
    private const float ClearY1 = 180.0f;
    private const float GroupWidth = 126.0f;
    private const float GroupHeight = 76.0f;
    private const float GroupY = 190.0f;
    private const float GroupLabel = 25.0f;
    private const float InventoryLabelY = 347.0f;
    private const float ListY = 375.0f;
    private const float HotbarY = 513.0f;
    private const uint FirstTint = 0x59B02020;
    private const uint SecondTint = 0x594060D0;
    private const string ClearKey = "arccreate.controller.clear";
    private const string SlotKey = "create.linked_controller.frequency_slot_";

    internal ControllerScreen(ControllerMenu handler, Inventory inventory, string title) : base(handler, inventory,
        title)
    {
        Initialize(false, PlayerId, handler, true, ControllerMenu.InventoryStart, ControllerSections.Hotbar,
            ControllerSections.End, false);
        QuickCraftDisabled = true;
    }

    public override int GetSectionStartOffset(SceneSection section)
    {
        return section switch
        {
            ControllerSections.Hotbar => ControllerMenu.HotbarStart,
            ControllerSections.Inventory => ControllerMenu.InventoryStart,
            _ => IsFrequency(section) ? (section - ControllerSections.Button) * 2 : 0
        };
    }

    public override void Layout()
    {
        ArrangeInventory(PanelX0, PanelY0, PanelX1, PanelY1, ListY, HotbarY, PanelSlide);
        for (int button = 0; button < MoveButtons.Count; button++)
            StageSlots(ControllerSections.Button + button, GetGroupX(button) + GroupWidth / 2.0f - StageSlot,
                GetGroupY(button) + GroupLabel, 2, 1, StageSlot);
        StageButton(ControllerSections.Clear, ClearX, ClearY0, ListRight, ClearY1);
        StageInventory(ControllerSections.Inventory, ControllerSections.Hotbar, ListX, ListY, HotbarY);
    }

    public override void DrawScene(MenuPainter painter)
    {
        DrawInventoryPanel(painter);
        StageLabel(painter, title, BackButtonRoom.ClearX(this, ListX, TitleY), TitleY, ClearX, false);
        DrawClear(painter);
        for (int button = 0; button < MoveButtons.Count; button++)
        {
            StageLabel(painter, L10N.GetString(ControllerButtons.GetNameKey(button)), GetGroupX(button),
                GetGroupY(button), GetGroupX(button) + GroupWidth, true);
            SceneSection section = ControllerSections.Button + button;
            DrawSection(painter, section);
            DrawTint(painter, section, 0, FirstTint);
            DrawTint(painter, section, 1, SecondTint);
        }

        StageInventoryLabel(painter, ListX, InventoryLabelY, ListRight);
        DrawSection(painter, ControllerSections.Inventory);
        DrawSection(painter, ControllerSections.Hotbar);
    }

    public override void HandleOtherClicked(int pad, SceneSection section, int buttonNum, bool quickKey)
    {
        if (section != ControllerSections.Clear || buttonNum != 0 || quickKey)
            return;
        Minecraft game = Minecraft.GetInstance();
        handler.ClickMenuButton(game.LocalPlayers[PlayerId], ControllerMenu.ClearButton);
        game.GameModes[PlayerId].HandleInventoryButtonClick(handler.ContainerId, ControllerMenu.ClearButton);
    }

    public override List<HtmlString> GetSectionHoverText(SceneSection section)
    {
        if (!IsFrequency(section) || HighlightSection != section || HighlightSlot < 0)
            return null;
        string name = L10N.GetString(ControllerButtons.GetNameKey(section - ControllerSections.Button));
        string text = L10N.GetString(SlotKey + (HighlightSlot + 1)).Replace("%1$s", name, StringComparison.Ordinal);
        return new List<HtmlString> { new(text, MinecraftColour.HTMLColorWhite, false, false, 0) };
    }

    public override uint OverrideTooltips(SceneSection section, ItemInstance slotItem, bool carriedIsItem,
        bool slotIsItem, bool carriedSameAsSlot, int slotSpace, ref ToolTipItem buttonA, ref ToolTipItem buttonX,
        ref ToolTipItem buttonY, ref ToolTipItem buttonRT, ref ToolTipItem buttonBack, ref ToolTipItem buttonLB,
        ref ToolTipItem buttonRB)
    {
        if (section == ControllerSections.Clear)
            buttonA = ToolTipItem.Select;
        if (!IsFrequency(section))
            return 0;
        buttonA = carriedIsItem ? ToolTipItem.Place : ToolTipItem.None;
        buttonX = ToolTipItem.None;
        buttonY = ToolTipItem.None;
        return 0;
    }

    private void DrawClear(MenuPainter painter)
    {
        SectionLayout clear = FindSection(ControllerSections.Clear);
        if (clear != null)
            Art.Button(painter, clear.X, clear.Y, clear.X + clear.Width, clear.Y + clear.Height,
                CurrentSection == ControllerSections.Clear, true, L10N.GetString(ClearKey), 1.0f);
    }

    private void DrawTint(MenuPainter painter, SceneSection section, int slot, uint tint)
    {
        float x = 0.0f;
        float y = 0.0f;
        float size = 0.0f;
        if (IsSlotEmpty(section, slot) && SectionRect(section, slot, ref x, ref y, ref size))
            painter.Rect(x, y, x + size, y + size, tint);
    }

    private static bool IsFrequency(SceneSection section)
    {
        return section >= ControllerSections.Button && section < ControllerSections.End;
    }

    private static float GetGroupX(int button) => ListX + button % Columns * GroupWidth;

    private static float GetGroupY(int button) => GroupY + button / Columns * GroupHeight;
}
