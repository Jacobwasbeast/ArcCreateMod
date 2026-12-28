using System;
using ArcCreate.Screens.Boards;
using ArcCreate.Trains.Schedules;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens.Schedules;

internal sealed class ScheduleScene : BoardScene
{
    private const string KeyPrefix = "arccreate.schedule.";
    private const string PromptPrefix = "tooltip.arccreate.";
    private const int LoopButton = (int)ChipKind.AddStep + 1;
    private const int SkipButton = LoopButton + 1;
    private const int ResetButton = LoopButton + 2;
    private const int FooterButtons = 3;
    private const int MostLines = 9;
    private const float Width = 250.0f;
    private const float SmallWidth = 218.0f;
    private const float Line = 21.0f;
    private const float ButtonHeight = 20.0f;
    private const float Gap = 4.0f;
    private const float BarRoom = 8.0f;
    private const float BarWidth = 5.0f;
    private const uint BarFill = 0xFF373737;
    private const uint BarThumb = 0xFFC6C6C6;

    private readonly SchedulePage _page = new();
    private readonly ScheduleDraft _draft;
    private int _shownEdits = -1;
    private int _first;
    private int _rows = 1;
    private float _pageWidth;
    private float _shownWidth;
    private float _listY;

    internal ScheduleScene(int pad, UILayer layer) : base(pad, layer)
    {
        _draft = new ScheduleDraft(ScheduleItem.Read(Player.GetMainHandItem()) ?? new Schedule());
        FocusOn(_draft.Schedule.Steps.Count == 0 ? (int)ChipKind.AddStep : (int)ChipKind.Step, 0);
    }

    private int MostFirst => Math.Max(0, _page.Lines.Count - _rows);

    public override int GetSceneType() => ScheduleScreens.ScheduleId;

    public override void Tick()
    {
        base.Tick();
        if (Player.GetMainHandItem().GetItem() is not ScheduleItem)
            NavigateBack();
    }

    public override void Destroy()
    {
        if (_draft.Edits > 0)
            Send(SchedulePackets.Write(_draft.Schedule));
        base.Destroy();
    }

    public override void UpdateTooltips()
    {
        switch (Focus.Kind)
        {
            case (int)ChipKind.Step or (int)ChipKind.Condition:
                bool canRemove = Focus.Index < _page.Chips.Count && _draft.CanRemove(_page.Chips[Focus.Index].Place);
                SetPrompts(PromptPrefix + "edit_part", canRemove ? PromptPrefix + "remove" : null, null);
                break;
            case <= (int)ChipKind.AddStep:
                SetPrompts(_draft.Schedule.IsFull ? null : StringId.TooltipsAdd, null, null);
                break;
            default:
                SetPrompts(StringId.TooltipsSelect, null, null);
                break;
        }
    }

    protected override void Arrange()
    {
        float width = IsSmall ? SmallWidth : Width;
        float fixedHeight = Inset * 2.0f + LineHeight + Gap + ButtonHeight;
        _pageWidth = width - Inset * 2.0f - ScheduleStrip.Width - BarRoom;
        Refresh();
        _rows = Math.Clamp((int)((RoomHeight - fixedHeight) / Line), 1, MostLines);
        _first = Math.Clamp(_first, 0, MostFirst);
        PlacePanel(width, fixedHeight + _rows * Line);
        _listY = PanelY + Inset + LineHeight;
        for (int i = 0; i < _page.Chips.Count; i++)
        {
            ScheduleChip chip = _page.Chips[i];
            if (chip.Line >= _first && chip.Line < _first + _rows)
                Cells.Add(new BoardCell((int)chip.Kind, i, Left + ScheduleStrip.Width + chip.X,
                    _listY + (chip.Line - _first) * Line + 1.0f, chip.Width, Line - 2.0f));
        }

        float button = (Right - Left - Gap * (FooterButtons - 1)) / FooterButtons;
        for (int i = 0; i < FooterButtons; i++)
            Cells.Add(new BoardCell(LoopButton + i, 0, Left + i * (button + Gap), PanelY + PanelHeight - Inset -
                ButtonHeight, button, ButtonHeight));
    }

    protected override void DrawBoard(MenuPainter painter)
    {
        DrawLine(painter, L10N.GetString("item.create.schedule"), Left, PanelY + Inset, Right - Left);
        for (int i = _first; i < _page.Lines.Count && i < _first + _rows; i++)
            DrawStripLine(painter, i, _listY + (i - _first) * Line);
        for (int i = 0; i < Cells.Count; i++)
            DrawCell(painter, Cells[i]);
        DrawBar(painter);
    }

    protected override void Press(BoardCell cell, BoardPress press, bool isHeld)
    {
        if (isHeld || press == BoardPress.Fourth)
            return;
        if (cell.Kind <= (int)ChipKind.AddStep)
            PressChip(_page.Chips[cell.Index], press == BoardPress.Third);
        else if (press == BoardPress.Use)
            PressButton(cell.Kind);
    }

    protected override void Scroll(int rows) => _first = Math.Clamp(_first + rows, 0, MostFirst);

    protected override void Turn(int pages)
    {
        Scroll(pages * _rows);
        Play(SoundEvents.UIScroll);
    }

    protected override bool ScrollPast(BoardCell from, int down)
    {
        if (from.Kind > (int)ChipKind.AddStep)
            return false;
        int line = _page.Chips[from.Index].Line;
        if (down < 0 ? line > _first || _first == 0 : line < _first + _rows - 1 || _first >= MostFirst)
            return false;
        Scroll(down);
        return true;
    }

    private void Refresh()
    {
        if (_shownEdits == _draft.Edits && _shownWidth == _pageWidth)
            return;
        ScheduleChip? focused = Focus.Kind <= (int)ChipKind.AddStep && Focus.Index < _page.Chips.Count
            ? _page.Chips[Focus.Index]
            : null;
        _page.Write(_draft.Schedule, _pageWidth);
        _shownWidth = _pageWidth;
        _shownEdits = _draft.Edits;
        if (_draft.Edited is { } edited)
        {
            _draft.Select(null);
            _shownEdits = _draft.Edits;
            Show(edited.IsStep ? ChipKind.Step : ChipKind.Condition, edited);
        }
        else if (focused is { } chip)
            Show(chip.Kind, chip.Place);
        UpdateTooltips();
    }

    private void Show(ChipKind kind, PartPlace place)
    {
        int index = _page.Find(kind, place);
        if (index == SchedulePage.None)
        {
            index = _page.Find(ChipKind.Step, new PartPlace(Math.Min(place.Step, _draft.Schedule.Steps.Count - 1)));
            if (index == SchedulePage.None)
                index = _page.Chips.Count - 1;
        }

        FocusOn((int)_page.Chips[index].Kind, index);
        int line = _page.Chips[index].Line;
        if (line < _first)
            _first = line;
        else if (line >= _first + _rows)
            _first = line - _rows + 1;
    }

    private void PressChip(ScheduleChip chip, bool isRemoving)
    {
        bool isPart = chip.Kind is ChipKind.Step or ChipKind.Condition;
        if (isRemoving ? !isPart || !_draft.CanRemove(chip.Place) : !isPart && _draft.Schedule.IsFull)
        {
            Play(SoundEvents.UICraftFail);
            return;
        }

        Play(SoundEvents.UIPress);
        if (isRemoving)
        {
            _draft.Remove(chip.Place);
            return;
        }

        PartPlace place = chip.Kind switch
        {
            ChipKind.AddCondition => _draft.AddCondition(chip.Place.Step, chip.Place.Wait),
            ChipKind.AddWait => _draft.AddWait(chip.Place.Step),
            ChipKind.AddStep => _draft.AddStep(),
            _ => chip.Place
        };
        if (!isPart)
            _draft.Select(place);
        ScheduleScreens.Edit(PlayerId, new PartRequest(_draft, place));
    }

    private void PressButton(int button)
    {
        Play(SoundEvents.UIPress);
        if (button == LoopButton)
            _draft.SwitchLoop();
        else if (_draft.Schedule.Steps.Count > 0)
            _draft.GoTo(button == ResetButton ? 0 : _draft.Schedule.Progress + 1);
    }

    private void DrawStripLine(MenuPainter painter, int index, float y)
    {
        ScheduleLine line = _page.Lines[index];
        ScheduleStrip.Draw(painter, line.Piece, Left, y, Line);
        DrawLine(painter, line.Label, Left + ScheduleStrip.Width, y + Line / 2.0f - TextRise, _pageWidth);
        if (line.Piece is StripPiece.Travel or StripPiece.Act && line.Step == _draft.Schedule.Progress)
            ScheduleStrip.DrawPointer(painter, Left, y, Line);
    }

    private void DrawCell(MenuPainter painter, BoardCell cell)
    {
        bool hasSteps = _draft.Schedule.Steps.Count > 0;
        switch (cell.Kind)
        {
            case (int)ChipKind.Step or (int)ChipKind.Condition:
                ScheduleChip chip = _page.Chips[cell.Index];
                DrawButton(painter, cell, "");
                ChipPainter.Draw(painter, Pen, cell, chip.Label, chip.Icon, IsFocused(cell));
                break;
            case LoopButton:
                DrawButton(painter, cell,
                    L10N.GetString(KeyPrefix + (_draft.Schedule.IsCyclic ? "loop_on" : "loop_off")));
                break;
            case SkipButton:
                DrawButton(painter, cell, L10N.GetString(KeyPrefix + "skip"), hasSteps);
                break;
            case ResetButton:
                DrawButton(painter, cell, L10N.GetString(KeyPrefix + "reset"), hasSteps);
                break;
            default:
                DrawButton(painter, cell, _page.Chips[cell.Index].Label, !_draft.Schedule.IsFull);
                break;
        }
    }

    private void DrawBar(MenuPainter painter)
    {
        if (MostFirst == 0)
            return;
        float height = _rows * Line;
        float x = Right - BarWidth;
        float thumb = MathF.Max(BarWidth, height * _rows / _page.Lines.Count);
        float y = _listY + (height - thumb) * _first / MostFirst;
        painter.Rect(x, _listY, Right, _listY + height, BarFill);
        painter.Rect(x + 1.0f, y + 1.0f, Right - 1.0f, y + thumb - 1.0f, BarThumb);
    }
}
