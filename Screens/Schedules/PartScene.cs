using System;
using System.Collections.Generic;
using System.Globalization;
using ArcCreate.Notices;
using ArcCreate.Screens.Boards;
using ArcCreate.Trains.Schedules;
using ArcCreate.Trains.Schedules.Instructions;
using ArcCreate.Trains.Schedules.Settings;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens.Schedules;

internal sealed class PartScene : BoardScene
{
    private const string KeyPrefix = "create.schedule.";
    private const string OwnPrefix = "arccreate.schedule.";
    private const int TypeSlider = 0;
    private const int SettingRow = 1;
    private const int StationSlider = 2;
    private const int UpButton = 3;
    private const int DownButton = 4;
    private const int CopyButton = 5;
    private const int RemoveButton = 6;
    private const float Width = 230.0f;
    private const float SmallWidth = 200.0f;
    private const float RowHeight = 20.0f;
    private const float Gap = 4.0f;
    private const float TextLine = 10.0f;

    private readonly ScheduleDraft _draft;
    private readonly PartCatalog _catalog;
    private readonly SchedulePart[] _kept;
    private readonly List<string> _hints = new();
    private readonly List<string> _stations = StationNames.Collect();
    private PartPlace _place;
    private SchedulePart _part;
    private int _type;
    private float _hintY;

    internal PartScene(int pad, UILayer layer, PartRequest request) : base(pad, layer)
    {
        _draft = request.Draft;
        _place = request.Place;
        _catalog = ScheduleDraft.GetCatalog(_place);
        _kept = new SchedulePart[_catalog.Count];
        _part = _draft.Get(_place);
        _type = _catalog.IndexOf(_part);
        FocusOn(TypeSlider, 0);
    }

    private bool HasStations => _part is TravelInstruction && _stations.Count > 1;

    public override int GetSceneType() => ScheduleScreens.PartId;

    public override void Tick()
    {
        base.Tick();
        if (Player.GetMainHandItem().GetItem() is not ScheduleItem)
            NavigateBack();
    }

    public override void UpdateTooltips()
    {
        bool isUsable = Focus.Kind != RemoveButton || _draft.CanRemove(_place);
        SetPrompts(isUsable ? StringId.TooltipsSelect : null, null, null);
    }

    protected override void Arrange()
    {
        float width = IsSmall ? SmallWidth : Width;
        WriteHints((int)(width - Inset * 2.0f));
        int rows = 1 + _part.Settings.Count + (HasStations ? 1 : 0) + (_place.IsStep ? 2 : 1);
        float hints = _hints.Count == 0 ? 0.0f : _hints.Count * TextLine + Gap;
        PlacePanel(width, Inset * 2.0f + LineHeight + rows * (RowHeight + Gap) - Gap + hints);
        float y = AddRow(TypeSlider, 0, PanelY + Inset + LineHeight);
        for (int i = 0; i < _part.Settings.Count; i++)
            y = AddRow(SettingRow, i, y);
        if (HasStations)
            y = AddRow(StationSlider, 0, y);
        _hintY = y;
        y += hints;
        if (_place.IsStep)
        {
            y = AddPair(UpButton, y);
            AddPair(CopyButton, y);
        }
        else
        {
            AddRow(RemoveButton, 0, y);
        }
    }

    protected override void DrawBoard(MenuPainter painter)
    {
        DrawLine(painter, L10N.GetString(KeyPrefix + (_place.IsStep ? "instruction" : "condition") + ".editor"), Left,
            PanelY + Inset, Right - Left);
        for (int i = 0; i < _hints.Count; i++)
            DrawLine(painter, _hints[i], Left, _hintY + i * TextLine, Right - Left, SoftLabel);
        for (int i = 0; i < Cells.Count; i++)
            DrawCell(painter, Cells[i]);
    }

    protected override void Press(BoardCell cell, BoardPress press, bool isHeld)
    {
        if (press != BoardPress.Use || isHeld)
            return;
        switch (cell.Kind)
        {
            case SettingRow:
                PressSetting(_part.Settings[cell.Index]);
                break;
            case UpButton when _place.Step > 0:
                Move(-1);
                break;
            case DownButton when _place.Step < _draft.Schedule.Steps.Count - 1:
                Move(1);
                break;
            case CopyButton when !_draft.Schedule.IsFull:
                Play(SoundEvents.UIPress);
                Follow(_draft.Duplicate(_place.Step));
                break;
            case RemoveButton when _draft.CanRemove(_place):
                Play(SoundEvents.UIPress);
                _draft.Remove(_place);
                NavigateBack();
                break;
        }
    }

    protected override bool Nudge(BoardCell cell, int steps)
    {
        switch (cell.Kind)
        {
            case TypeSlider:
                SetType(_type + Math.Sign(steps));
                return true;
            case StationSlider:
                SetStation(FindStation() + Math.Sign(steps));
                return true;
            case SettingRow when _part.Settings[cell.Index] is SlidingSetting setting:
                Note(setting.Move(steps));
                return true;
            default:
                return false;
        }
    }

    protected override void SlideTo(BoardCell cell, float share)
    {
        share = Math.Clamp(share, 0.0f, 1.0f);
        if (cell.Kind == TypeSlider)
            SetType((int)MathF.Round(share * (_catalog.Count - 1)));
        else if (cell.Kind == StationSlider)
            SetStation((int)MathF.Round(share * (_stations.Count - 1)));
        else if (cell.Kind == SettingRow &&
                 _part.Settings[cell.Index] is SlidingSetting setting and not TypedNumberSetting)
            Note(setting.MoveTo(share));
    }

    protected override void TakeText(int kind, string text)
    {
        if (_part.Settings[kind - SettingRow] is TextSetting setting)
            setting.Text = text;
        else if (_part.Settings[kind - SettingRow] is TypedNumberSetting number &&
                 int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int value))
            number.Set(value);
        _draft.NoteEdit();
    }

    private float AddRow(int kind, int index, float y)
    {
        Cells.Add(new BoardCell(kind, index, Left, y, Right - Left, RowHeight));
        return y + RowHeight + Gap;
    }

    private float AddPair(int kind, float y)
    {
        float width = (Right - Left - Gap) / 2.0f;
        Cells.Add(new BoardCell(kind, 0, Left, y, width, RowHeight));
        Cells.Add(new BoardCell(kind + 1, 0, Left + width + Gap, y, width, RowHeight));
        return y + RowHeight + Gap;
    }

    private void DrawCell(MenuPainter painter, BoardCell cell)
    {
        switch (cell.Kind)
        {
            case TypeSlider:
                DrawSlider(painter, cell, L10N.GetString(_catalog.GetTitleKey(_type)),
                    _type / (_catalog.Count - 1.0f));
                break;
            case SettingRow:
                DrawSetting(painter, cell, _part.Settings[cell.Index]);
                break;
            case StationSlider:
                int station = FindStation();
                DrawSlider(painter, cell, station < 0
                        ? L10N.GetString(OwnPrefix + "stations")
                        : Phrase.Of(OwnPrefix + "station", Phrase.Print(station + 1), Phrase.Print(_stations.Count)),
                    Math.Max(0, station) / (_stations.Count - 1.0f));
                break;
            case UpButton:
                DrawButton(painter, cell, L10N.GetString(OwnPrefix + "move_up"), _place.Step > 0);
                break;
            case DownButton:
                DrawButton(painter, cell, L10N.GetString(OwnPrefix + "move_down"),
                    _place.Step < _draft.Schedule.Steps.Count - 1);
                break;
            case CopyButton:
                DrawButton(painter, cell, L10N.GetString(OwnPrefix + "duplicate"), !_draft.Schedule.IsFull);
                break;
            case RemoveButton:
                DrawButton(painter, cell, L10N.GetString(OwnPrefix + "remove"), _draft.CanRemove(_place));
                break;
        }
    }

    private void DrawSetting(MenuPainter painter, BoardCell cell, PartSetting setting)
    {
        string title = L10N.GetString(setting.TitleKey);
        switch (setting)
        {
            case TextSetting text:
                DrawField(painter, cell, text.Text, title);
                break;
            case ItemSetting item:
                DrawButton(painter, cell, "");
                ChipPainter.Draw(painter, Pen, cell, title + ": " +
                    (item.Item.IsEmpty() ? L10N.GetString(OwnPrefix + "none") : item.Item.GetHoverName()), item.Item,
                    IsFocused(cell));
                break;
            case TypedNumberSetting number:
                DrawButton(painter, cell, title + ": " + number.Print());
                break;
            case SlidingSetting sliding:
                DrawSlider(painter, cell, title + ": " + sliding.Print(), sliding.Share);
                break;
        }
    }

    private void PressSetting(PartSetting setting)
    {
        int kind = SettingRow + Focus.Index;
        switch (setting)
        {
            case TextSetting text:
                RequestText(kind, L10N.GetString(setting.TitleKey), text.Text, text.Longest);
                break;
            case TypedNumberSetting number:
                RequestText(kind, L10N.GetString(setting.TitleKey), number.Print(), number.Digits);
                break;
            case ItemSetting item:
                Play(SoundEvents.UIPress);
                ScheduleScreens.PickItem(PlayerId, new ItemRequest(_draft, item));
                break;
        }
    }

    private void WriteHints(int width)
    {
        _hints.Clear();
        foreach (string key in _part.Hints)
            WrappedText.Write(L10N.GetString(key), width, _hints);
    }

    private void SetType(int type)
    {
        type = Math.Clamp(type, 0, _catalog.Count - 1);
        if (type == _type)
            return;
        _kept[_type] = _part;
        _type = type;
        _part = _kept[type] ?? _catalog.Make(type);
        _draft.Replace(_place, _part);
        Play(SoundEvents.UIScroll);
    }

    private int FindStation() => _stations.IndexOf(((TravelInstruction)_part).Station);

    private void SetStation(int index)
    {
        index = Math.Clamp(index, 0, _stations.Count - 1);
        if (index == FindStation())
            return;
        ((TravelInstruction)_part).Station = _stations[index];
        Note(true);
    }

    private void Note(bool isNew)
    {
        if (!isNew)
            return;
        _draft.NoteEdit();
        Play(SoundEvents.UIScroll);
    }

    private void Move(int by)
    {
        Play(SoundEvents.UIPress);
        Follow(_draft.Move(_place.Step, by));
    }

    private void Follow(PartPlace place)
    {
        _draft.Select(place);
        _place = place;
        _part = _draft.Get(place);
        Array.Clear(_kept);
    }
}
