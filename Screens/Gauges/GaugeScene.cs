using System;
using System.Globalization;
using ArcCreate.Packages;
using ArcCreate.Screens.Boards;
using ArcCreate.Stock.Gauges;
using static ArcCreate.Screens.Gauges.GaugeCells;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Items;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens.Gauges;

internal sealed class GaugeScene : AddressBoardScene
{
    private const string OldPrefix = "create.gui.factory_panel.";
    private const string KeyPrefix = "arccreate.gauge.";
    private const string PromptPrefix = "tooltip.arccreate.gauge_";
    private const string UnitPrefix = "create.schedule.condition.threshold.";
    private const int GridSize = 3;
    private const float Width = 302.0f;
    private const float Cell = 20.0f;
    private const float BigCell = 24.0f;
    private const float RowHeight = 18.0f;
    private const float RowStep = 22.0f;
    private const float ButtonStep = 20.5f;
    private const float SideWidth = 70.0f;
    private const float Gap = 4.0f;
    private const float ArrowRoom = 27.0f;
    private const float ShaftLength = 14.0f;
    private const float ShaftReach = 2.0f;
    private const int HeadLength = 7;
    private const uint ArrowColour = 0xFF8B8B8B;

    private static readonly ItemInstance s_box = new(PackageStyles.Default);

    private readonly GaugePlace _place;
    private readonly GaugeDraft _draft;
    private readonly GaugeWords _words;
    private readonly GaugePanel _panel;

    internal GaugeScene(int pad, UILayer layer, GaugePanel panel) : base(pad, layer)
    {
        _panel = panel;
        _place = panel.Place;
        _draft = new GaugeDraft(panel);
        _words = new GaugeWords(panel, _draft);
        FocusOn(TargetSlider, 0);
    }

    private bool IsRestocker => _panel.Gauge.IsRestocker;
    private string AddressKey => OldPrefix + (IsRestocker ? "restocker_address" : "recipe_address");
    private float GridY => PanelY + Inset + LineHeight;

    public override int GetSceneType() => GaugeScreens.SettingsId;

    public override void Tick()
    {
        base.Tick();
        if (GaugePanel.Find(Player.Level, _place) != _panel || _panel.Item.IsEmpty() || !IsInReach(_place.Pos))
        {
            _draft.Forget();
            NavigateBack();
            return;
        }

        _draft.Refresh();
    }

    public override void Destroy()
    {
        Submit();
        base.Destroy();
    }

    public override void UpdateTooltips()
    {
        switch (Focus.Kind)
        {
            case InputCell when !_draft.IsCrafting && Focus.Index < _panel.Inputs.Count:
                SetPrompts(PromptPrefix + "more", PromptPrefix + "less", PromptPrefix + "disconnect");
                break;
            case OutputCell when !_draft.IsCrafting && !IsRestocker:
                SetPrompts(PromptPrefix + "more", PromptPrefix + "less", null);
                break;
            case LinkCell:
                SetPrompts(PromptPrefix + "disconnect", null, null);
                break;
            case PromiseCell when _panel.Stock.Promised > 0:
                SetPrompts(PromptPrefix + "clear", null, null);
                break;
            case InputCell or OutputCell or PromiseCell or TargetSlider or ExpirySlider:
                SetPrompts(null, null, null);
                break;
            default:
                SetPrompts(StringId.TooltipsSelect, null, null);
                break;
        }
    }

    protected override void Arrange()
    {
        float gridHeight = IsRestocker ? Cell : Cell * GridSize;
        PlacePanel(Width, Inset * 2.0f + LineHeight * 2.0f + gridHeight + Gap + RowStep * GridSize - Gap / 2.0f);
        if (IsRestocker)
            Cells.Add(new BoardCell(OutputCell, 0, Left, GridY, Cell, Cell));
        else
            ArrangeRecipe();
        float side = Right - SideWidth;
        float wide = side - Gap - Left;
        float y = GridY + gridHeight + Gap;
        Cells.Add(new BoardCell(TargetSlider, 0, Left, y, wide, RowHeight));
        Cells.Add(new BoardCell(UnitButton, 0, side, y, SideWidth, RowHeight));
        y += RowStep;
        ArrangeAddress(AddressField, SavedButton, Left, y, wide, RowHeight);
        Cells.Add(new BoardCell(PromiseCell, 0, side, y - 1.0f, Cell, Cell));
        if (_panel.Links.Count > 0)
            Cells.Add(new BoardCell(LinkCell, 0, side + Cell + Gap, y - 1.0f, Cell, Cell));
        y += RowStep;
        Cells.Add(new BoardCell(ExpirySlider, 0, Left, y, wide, RowHeight));
        Cells.Add(new BoardCell(ResetButton, 0, side, y, SideWidth, RowHeight));
    }

    protected override void DrawBoard(MenuPainter painter)
    {
        float room = Right - Left;
        string status = _words.DescribeStock();
        int statusWidth = painter.Width(status);
        DrawLine(painter, L10N.GetString(OldPrefix + (IsRestocker ? "title_as_restocker" : "title_as_recipe")), Left,
            PanelY + Inset, room - statusWidth - Gap);
        DrawLine(painter, status, Right - statusWidth, PanelY + Inset, statusWidth, SoftLabel);
        if (IsRestocker)
            DrawLine(painter, _panel.Item.GetHoverName(), Left + Cell + Gap, GridY + Cell / 2.0f - TextRise,
                room - Cell - Gap);
        else
            DrawArrow(painter);
        for (int i = 0; i < Cells.Count; i++)
            DrawCell(painter, Cells[i]);
        DrawLine(painter, _words.Describe(Focus), Left, PanelY + PanelHeight - Inset - LineHeight + TextRise, room,
            SoftLabel);
    }

    protected override void DrawOver(MenuPainter painter)
    {
        DrawFocus(painter, InputCell);
        DrawFocus(painter, OutputCell);
        DrawFocus(painter, PromiseCell);
        DrawFocus(painter, LinkCell);
    }

    protected override bool Nudge(BoardCell cell, int steps)
    {
        switch (cell.Kind)
        {
            case TargetSlider:
                Sound(_draft.SetTarget(_draft.Settings.Target + steps));
                return true;
            case ExpirySlider:
                Sound(_draft.SetExpiry(_draft.Settings.Expiry + Math.Sign(steps)));
                return true;
            default:
                return false;
        }
    }

    protected override void SlideTo(BoardCell cell, float share)
    {
        if (cell.Kind == TargetSlider)
            Sound(_draft.SetTarget((int)MathF.Round(share * GaugeSettings.HighestTarget)));
        else if (cell.Kind == ExpirySlider)
            Sound(_draft.SetExpiry(
                GaugeSettings.Never + (int)MathF.Round(share * (GaugeSettings.LongestWait - GaugeSettings.Never))));
    }

    protected override void Press(BoardCell cell, BoardPress press, bool isHeld)
    {
        int step = press == BoardPress.Third ? -Step : Step;
        switch (cell.Kind)
        {
            case InputCell when !_draft.IsCrafting && cell.Index < _panel.Inputs.Count:
                GaugeWire input = _panel.Inputs[cell.Index];
                if (press != BoardPress.Fourth)
                    Sound(_draft.ChangeAmount(input, step));
                else if (!isHeld)
                    Act(GaugeAction.RemoveInput, input.From);
                break;
            case OutputCell when !_draft.IsCrafting && !IsRestocker && press != BoardPress.Fourth:
                Sound(_draft.ChangeOutput(step));
                break;
            default:
                if (press == BoardPress.Use && !isHeld)
                    Choose(cell.Kind);
                break;
        }

        UpdateTooltips();
    }

    protected override void TakeText(int kind, string text) => _draft.SetAddress(text);

    private static void Sound(bool isChanged)
    {
        if (isChanged)
            Play(SoundEvents.UIScroll);
    }

    private void Choose(int kind)
    {
        switch (kind)
        {
            case AddButton:
                Leave(false);
                break;
            case MoveButton:
                Leave(true);
                break;
            case CraftButton when _draft.HasRecipe:
                Play(SoundEvents.UIPress);
                _draft.SwitchCrafting();
                break;
            case UnitButton:
                Play(SoundEvents.UIPress);
                _draft.SwitchUnit();
                break;
            case AddressField:
                RequestText(AddressField, L10N.GetString(AddressKey), _draft.Settings.Address,
                    PackageAddress.Longest);
                break;
            case SavedButton:
                _draft.SetAddress(PickSaved(_draft.Settings.Address));
                break;
            case PromiseCell when _panel.Stock.Promised > 0:
                Act(GaugeAction.ForgetPromises);
                break;
            case LinkCell:
                Act(GaugeAction.RemoveLinks);
                break;
            case ResetButton:
                _draft.Forget();
                Act(GaugeAction.Reset);
                NavigateBack();
                break;
        }
    }

    private void Leave(bool isMoving)
    {
        Play(SoundEvents.UIPress);
        GaugeWiring.Of(PlayerId).Start(_place, isMoving, PlayerId);
        NavigateBack();
    }

    private void Act(GaugeAction action, GaugePlace input = default)
    {
        Play(SoundEvents.UIPress);
        Submit();
        Send(GaugePackets.WriteAction(_place, action, input));
    }

    private void Submit()
    {
        if (!_draft.IsChanged)
            return;
        Send(GaugePackets.WriteSettings(_place, _draft.Settings, _panel.Inputs, _draft.GetAmount));
        _draft.Forget();
    }

    private void ArrangeRecipe()
    {
        for (int i = 0; i < GridSize * GridSize; i++)
            Cells.Add(new BoardCell(InputCell, i, Left + i % GridSize * Cell, GridY + i / GridSize * Cell, Cell,
                Cell));
        float x = Left + GridSize * Cell + ArrowRoom + Gap;
        Cells.Add(new BoardCell(OutputCell, 0, x, GridY + (GridSize * Cell - BigCell) / 2.0f, BigCell, BigCell));
        x += BigCell + Gap * 2.0f;
        for (int kind = AddButton; kind <= CraftButton; kind++)
            Cells.Add(new BoardCell(kind, 0, x, GridY + (kind - AddButton) * ButtonStep, Right - x, RowHeight));
    }

    private void DrawArrow(MenuPainter painter)
    {
        float x = Left + GridSize * Cell + Gap;
        float y = GridY + GridSize * Cell / 2.0f;
        painter.Rect(x, y - ShaftReach, x + ShaftLength, y + ShaftReach, ArrowColour);
        for (int i = 0; i < HeadLength; i++)
            painter.Rect(x + ShaftLength + i, y - HeadLength + i, x + ShaftLength + i + 1.0f,
                y + HeadLength - i, ArrowColour);
    }

    private void DrawCell(MenuPainter painter, BoardCell cell)
    {
        GaugeSettings settings = _draft.Settings;
        switch (cell.Kind)
        {
            case InputCell when _draft.IsCrafting:
                Pen.Slot(painter, cell, IsFocused(cell), _draft.Pattern[cell.Index].Stack, BoardPen.NoCount);
                break;
            case InputCell when cell.Index < _panel.Inputs.Count:
                GaugeWire input = _panel.Inputs[cell.Index];
                Pen.Slot(painter, cell, IsFocused(cell), _draft.GetItem(input), _draft.GetAmount(input));
                break;
            case InputCell:
                Pen.Slot(painter, cell, IsFocused(cell));
                break;
            case OutputCell:
                Pen.Slot(painter, cell, IsFocused(cell), _panel.Item, IsRestocker ? BoardPen.NoCount : settings.Output);
                break;
            case AddButton:
                DrawButton(painter, cell, L10N.GetString(KeyPrefix + "add_input"));
                break;
            case MoveButton:
                DrawButton(painter, cell, L10N.GetString(KeyPrefix + "move"));
                break;
            case CraftButton:
                DrawButton(painter, cell, L10N.GetString(KeyPrefix + (!_draft.HasRecipe ? "crafting_none"
                    : _draft.IsCrafting ? "crafting_on" : "crafting_off")), _draft.HasRecipe);
                break;
            case TargetSlider:
                DrawSlider(painter, cell, settings.Target == 0 ? L10N.GetString(KeyPrefix + "no_target")
                    : Fill(KeyPrefix + "target", GaugeWords.Print(settings.Target)),
                    settings.Target / (float)GaugeSettings.HighestTarget);
                break;
            case UnitButton:
                DrawButton(painter, cell, L10N.GetString(UnitPrefix + (settings.IsByStack ? "stacks" : "items")));
                break;
            case AddressField:
                DrawField(painter, cell, settings.Address, L10N.GetString(AddressKey));
                break;
            case SavedButton:
                DrawSaved(painter, cell);
                break;
            case PromiseCell:
                Pen.Slot(painter, cell, IsFocused(cell), s_box, _panel.Stock.Promised);
                break;
            case LinkCell:
                Pen.Slot(painter, cell, IsFocused(cell), GetLinkIcon(), BoardPen.NoCount);
                break;
            case ExpirySlider:
                DrawSlider(painter, cell, GaugeWords.DescribeExpiry(settings.Expiry),
                    (settings.Expiry - GaugeSettings.Never) / (float)(GaugeSettings.LongestWait - GaugeSettings.Never));
                break;
            case ResetButton:
                DrawButton(painter, cell, L10N.GetString(KeyPrefix + "reset"));
                break;
        }
    }

    private ItemInstance GetLinkIcon()
    {
        BlockState link = _panel.Level.GetBlockState(_panel.Links[0].From.Pos);
        return link.GetMaterial() == Material.Air ? ItemInstance.Empty : new ItemInstance(link.GetBlock());
    }
}
