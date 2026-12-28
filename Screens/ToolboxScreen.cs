using System.Collections.Generic;
using System.Globalization;
using Arc.Api.Client.Networking;
using Arc.Api.Client.Screen;
using ArcCreate.Equipment.Toolboxes;
using ArcCreate.Rendering;
using ArcCreate.Rendering.Equipment;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Hud;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Packs;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens;

public sealed class ToolboxScreen : HandledScreen<ToolboxMenu>
{
    private const float PanelX0 = 424.0f;
    private const float PanelY0 = 136.0f;
    private const float PanelX1 = 855.0f;
    private const float PanelY1 = 572.0f;
    private const float PanelSlide = 50.0f;
    private const float ListX = 450.0f;
    private const float ListRight = 828.0f;
    private const float TitleY = 155.0f;
    private const float RingX = ListX;
    private const float RingY = 186.0f;
    private const float RingPitch = 50.0f;
    private const float ButtonInset = 3.0f;
    private const float ButtonIcon = 32.0f;
    private const float InventoryLabelY = 347.0f;
    private const float ListY = 375.0f;
    private const float HotbarY = 513.0f;
    private const float PictureX = 718.0f;
    private const float PictureY = 266.0f;
    private const float PictureSize = 116.0f;
    private const float PictureDepth = 200.0f;
    private const float PictureTilt = 22.0f;
    private const float PictureTurn = 202.0f;
    private const float ItemPixels = 16.0f;
    private const int CountRight = 17;
    private const int CountTop = 9;
    private const uint CountColour = 0xFFFFFFFF;
    private const string DepositKey = "create.toolbox.depositBox";

    private static readonly GuiRegion s_depositIcon = GuiSheet.GetIcon(11, 3);

    private readonly HudPainter _painter = new();

    internal ToolboxScreen(ToolboxMenu handler, Inventory inventory, string title) : base(handler, inventory, title)
    {
        Initialize(false, PlayerId, handler, true, ToolboxMenu.InventoryStart, ToolboxSections.Hotbar,
            ToolboxSections.End, false);
        QuickCraftDisabled = true;
    }

    public override int GetSectionStartOffset(SceneSection section)
    {
        return section switch
        {
            ToolboxSections.Hotbar => ToolboxMenu.HotbarStart,
            ToolboxSections.Inventory => ToolboxMenu.InventoryStart,
            ToolboxSections.Left => ToolboxMenu.LeftStart,
            ToolboxSections.Right => ToolboxMenu.RightStart,
            ToolboxSections.Bottom => ToolboxMenu.BottomStart,
            _ => 0
        };
    }

    public override void Layout()
    {
        ArrangeInventory(PanelX0, PanelY0, PanelX1, PanelY1, ListY, HotbarY, PanelSlide);
        StageSlots(ToolboxSections.Top, RingX, RingY, 3, 1, RingPitch);
        StageSlots(ToolboxSections.Left, RingX, RingY + RingPitch, 1, 1, RingPitch);
        StageSlots(ToolboxSections.Right, RingX + RingPitch * 2.0f, RingY + RingPitch, 1, 1, RingPitch);
        StageSlots(ToolboxSections.Bottom, RingX, RingY + RingPitch * 2.0f, 3, 1, RingPitch);
        StageButton(ToolboxSections.Deposit, RingX + RingPitch + ButtonInset, RingY + RingPitch + ButtonInset,
            RingX + RingPitch * 2.0f - ButtonInset, RingY + RingPitch * 2.0f - ButtonInset);
        StageInventory(ToolboxSections.Inventory, ToolboxSections.Hotbar, ListX, ListY, HotbarY);
    }

    public override void DrawScene(MenuPainter painter)
    {
        DrawInventoryPanel(painter);
        StageLabel(painter, title, BackButtonRoom.ClearX(this, ListX, TitleY), TitleY, ListRight, false);
        DrawPicture();
        for (SceneSection section = ToolboxSections.Top; section < ToolboxSections.End; section++)
            DrawCompartments(painter, section);
        DrawDeposit(painter);
        StageInventoryLabel(painter, ListX, InventoryLabelY, ListRight);
        DrawSection(painter, ToolboxSections.Inventory);
        DrawSection(painter, ToolboxSections.Hotbar);
    }

    public override void HandleOtherClicked(int pad, SceneSection section, int buttonNum, bool quickKey)
    {
        if (section == ToolboxSections.Deposit && buttonNum == 0 && !quickKey)
            ClientPlayNetworking.Send(Minecraft.GetInstance().LocalPlayers[PlayerId].PacketListener,
                ToolboxChannel.Deposit, ToolboxChannel.WriteDeposit(handler.Toolbox.Pos));
    }

    public override List<HtmlString> GetSectionHoverText(SceneSection section)
    {
        return section == ToolboxSections.Deposit
            ? new List<HtmlString>
                { new(L10N.GetString(DepositKey), MinecraftColour.HTMLColorWhite, false, false, 0) }
            : null;
    }

    public override uint OverrideTooltips(SceneSection section, ItemInstance slotItem, bool carriedIsItem,
        bool slotIsItem, bool carriedSameAsSlot, int slotSpace, ref ToolTipItem buttonA, ref ToolTipItem buttonX,
        ref ToolTipItem buttonY, ref ToolTipItem buttonRT, ref ToolTipItem buttonBack, ref ToolTipItem buttonLB,
        ref ToolTipItem buttonRB)
    {
        if (section == ToolboxSections.Deposit)
            buttonA = ToolTipItem.Select;
        return 0;
    }

    private void DrawCompartments(MenuPainter painter, SceneSection section)
    {
        SectionLayout layout = FindSection(section);
        for (int index = 0; layout != null && index < layout.Columns; index++)
        {
            int compartment = ToolboxMenu.GetCompartment(GetSectionStartOffset(section) + index);
            int count = handler.Toolbox.Inventory.CountItems(compartment);
            float x = 0.0f;
            float y = 0.0f;
            float size = 0.0f;
            if (!SectionRect(section, index, ref x, ref y, ref size))
                continue;
            if (count == 0)
            {
                DrawSlot(painter, section, index, null);
                ItemInstance filter = handler.Toolbox.Inventory.GetFilter(compartment);
                if (!filter.IsEmpty())
                    DrawGhost(painter, section, index, filter, false);
                continue;
            }

            float cellX = 0.0f;
            float cellY = 0.0f;
            float pitch = 0.0f;
            SlotCell(section, index, ref cellX, ref cellY, ref pitch);
            MenuLegacyArt.Slot(painter, cellX, cellY, pitch, section == HighlightSection && index == HighlightSlot,
                1.0f);
            DrawItemAt(handler.Toolbox.Inventory.GetSample(compartment), x, y, size, 1.0f, false);
            DrawCount(painter, count, x, y, size / ItemPixels);
        }
    }

    private static void DrawCount(MenuPainter painter, int count, float x, float y, float scale)
    {
        if (count < 2)
            return;
        string text = count.ToString(CultureInfo.InvariantCulture);
        painter.Scaled(text, x + (CountRight - painter.Width(text)) * scale, y + CountTop * scale, scale, CountColour,
            true);
    }

    private void DrawDeposit(MenuPainter painter)
    {
        SectionLayout button = FindSection(ToolboxSections.Deposit);
        if (button == null)
            return;
        Art.Button(painter, button.X, button.Y, button.X + button.Width, button.Y + button.Height,
            CurrentSection == ToolboxSections.Deposit, true, "", 1.0f);
        float size = ButtonIcon * StageScale;
        GuiSheet.Icons.Draw(painter, s_depositIcon, button.X + (button.Width - size) / 2.0f,
            button.Y + (button.Height - size) / 2.0f, size / s_depositIcon.Width);
    }

    private void DrawPicture()
    {
        if (handler.Toolbox.Level == null || handler.Toolbox.Shell is not { } shell)
            return;
        float ticks = Minecraft.GetInstance().Timer.RenderPartialTicks;
        float size = PictureSize * StageScale;
        _painter.BeginItems();
        Minecraft.GetInstance().Textures.BindTexture(Textures.BlocksLocation);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(StageX(PictureX), StageY(PictureY), PictureDepth);
        GlStateManager.Scalef(size, -size, size);
        GlStateManager.Rotatef(PictureTilt, 1.0f, 0.0f, 0.0f);
        GlStateManager.Rotatef(PictureTurn, 0.0f, 1.0f, 0.0f);
        ToolboxParts.DrawBody(shell.Color);
        ToolboxParts.DrawMoving(shell.Color, handler.Toolbox.Lid.GetLid(ticks), handler.Toolbox.Lid.GetDrawers(ticks));
        GlStateManager.PopMatrix();
        _painter.EndItems();
    }
}
