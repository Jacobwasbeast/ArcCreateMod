using System;
using System.Collections.Generic;
using ArcCreate.Contraptions;
using ArcCreate.Decoration.Doors;
using ArcCreate.Screens.Boards;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Stations;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Core;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens.Trains;

internal sealed class TrainStationScene : BoardScene
{
    private const string KeyPrefix = "create.station.";
    private const string DoorsKey = "create.contraption.door_control.";
    private const int NameField = 0;
    private const int TrainField = 1;
    private const int LookSlider = 2;
    private const int DoorSlider = 3;
    private const int BuildButton = 4;
    private const int AssembleButton = 5;
    private const int CancelButton = 6;
    private const int ScheduleButton = 7;
    private const float Width = 214.0f;
    private const float FieldHeight = 18.0f;
    private const float ButtonHeight = 20.0f;
    private const float Gap = 4.0f;
    private const float TextLine = 10.0f;

    private static readonly string[] s_doorNames = { "all", "north", "east", "south", "west", "none" };

    private readonly BlockPos _pos;
    private readonly StationBlockEntity _station;
    private readonly TrainStrip _strip = new();
    private readonly List<string> _lines = new();
    private readonly List<float> _lineTops = new();
    private float _textHeight;
    private bool _wasAssembling;
    private float _stripY;
    private float _textY;

    internal TrainStationScene(int pad, UILayer layer, BlockPos pos) : base(pad, layer)
    {
        _pos = pos;
        _station = Player.Level.GetBlockEntity(pos) as StationBlockEntity;
        _wasAssembling = _station is { IsAssembling: true };
        FocusOn(_wasAssembling ? AssembleButton : BuildButton, 0);
        ShowTrain();
    }

    private bool IsAssembling => _station.IsAssembling;

    private bool HasSchedule => Train != null && _station.Status is { IsPresent: true, IsScheduled: true };

    private Train Train => _strip.IsLeaving ? null : _strip.Shown;

    public override int GetSceneType() => TrainScreens.StationId;

    public override void Tick()
    {
        base.Tick();
        if (_station is not { Removed: false, Station: not null } || !IsInReach(_pos))
            NavigateBack();
        else
            Follow();
    }

    public override void UpdateTooltips()
    {
        bool isUsable = Focus.Kind != BuildButton || FindRefusal() == null;
        SetPrompts(isUsable ? StringId.TooltipsSelect : null, null, null);
    }

    protected override void Arrange()
    {
        WriteLines();
        if (IsAssembling)
        {
            PlacePanel(Width, Inset * 2.0f + LineHeight + _textHeight + ButtonHeight * 2.0f + Gap);
            _textY = PanelY + Inset + LineHeight;
            float bottom = PanelY + PanelHeight - Inset;
            Add(CancelButton, bottom - ButtonHeight, ButtonHeight);
            Add(AssembleButton, bottom - ButtonHeight * 2.0f - Gap, ButtonHeight);
            return;
        }

        float train = Train == null ? 0.0f : FieldHeight + ButtonHeight + Gap * 2.0f;
        if (HasSchedule)
            train += ButtonHeight + Gap;
        PlacePanel(Width, Inset * 2.0f + LineHeight + FieldHeight + TrainStrip.Height + train + ButtonHeight * 2.0f +
            Gap * 3.0f + _textHeight);
        float y = PanelY + Inset + LineHeight;
        y = Add(NameField, y, FieldHeight);
        _stripY = y;
        y += TrainStrip.Height + Gap;
        if (Train != null)
        {
            y = Add(TrainField, y, FieldHeight);
            y = Add(LookSlider, y, ButtonHeight);
        }

        if (HasSchedule)
            y = Add(ScheduleButton, y, ButtonHeight);

        y = Add(BuildButton, y, ButtonHeight);
        _textY = y;
        Add(DoorSlider, y + _textHeight, ButtonHeight);
    }

    protected override void DrawBoard(MenuPainter painter)
    {
        DrawLine(painter, L10N.GetString(IsAssembling ? KeyPrefix + "assembly_title" : "block.create.track_station"),
            Left, PanelY + Inset, Right - Left);
        for (int i = 0; i < _lines.Count; i++)
            DrawLine(painter, _lines[i], Left, _textY + _lineTops[i], Right - Left, SoftLabel);
        if (!IsAssembling)
            DrawStrip(painter);
        for (int i = 0; i < Cells.Count; i++)
            DrawCell(painter, Cells[i]);
    }

    protected override void Press(BoardCell cell, BoardPress press, bool isHeld)
    {
        if (press != BoardPress.Use || isHeld)
            return;
        switch (cell.Kind)
        {
            case NameField:
                RequestText(NameField, L10N.GetString("arccreate.station.name"), _station.Station.Name,
                    StationPackets.LongestName);
                break;
            case TrainField:
                RequestText(TrainField, L10N.GetString("arccreate.station.train_name"), Train.Name,
                    StationPackets.LongestTrainName);
                break;
            case BuildButton when FindRefusal() == null:
                Do(StationAction.StartAssembling);
                break;
            case ScheduleButton:
                Do(StationAction.TakeSchedule);
                break;
            case AssembleButton:
                Do(StationAction.Assemble);
                break;
            case CancelButton:
                Do(StationAction.StopAssembling);
                break;
        }
    }

    protected override bool Nudge(BoardCell cell, int steps)
    {
        switch (cell.Kind)
        {
            case LookSlider:
                SetLook(Train.Look + steps);
                return true;
            case DoorSlider:
                SetDoors((int)_station.Doors + steps);
                return true;
            default:
                return false;
        }
    }

    protected override void SlideTo(BoardCell cell, float share)
    {
        if (cell.Kind == LookSlider)
            SetLook((int)MathF.Round(share * (TrainLooks.Count - 1)));
        else if (cell.Kind == DoorSlider)
            SetDoors((int)MathF.Round(share * (DoorControls.Count - 1)));
    }

    protected override void TakeText(int kind, string text)
    {
        if (text.Length == 0)
            return;
        if (kind == NameField)
            Send(StationPackets.WriteName(_pos, text));
        else if (Train is { } train)
            Send(StationPackets.WriteTrain(_pos, text, train.Look));
    }

    private float Add(int kind, float y, float height)
    {
        Cells.Add(new BoardCell(kind, 0, Left, y, Right - Left, height));
        return y + height + Gap;
    }

    private void DrawStrip(MenuPainter painter)
    {
        _strip.Draw(painter, Left, _stripY, Right - Left);
        if (_strip.Shown == null)
            painter.Centred(L10N.GetString(KeyPrefix + "idle"), (int)((Left + Right) / 2.0f),
                (int)(_stripY + TrainStrip.Height / 2.0f - TextRise), 0xFFA0A0A0, false);
    }

    private void DrawCell(MenuPainter painter, BoardCell cell)
    {
        switch (cell.Kind)
        {
            case NameField:
                DrawField(painter, cell, _station.Station.Name, "");
                break;
            case TrainField:
                DrawField(painter, cell, GetTrainName(Train), "");
                break;
            case LookSlider:
                DrawSlider(painter, cell, Fill("arccreate.train.look", L10N.GetString(TrainLooks.GetKey(Train.Look))),
                    Train.Look / (TrainLooks.Count - 1.0f));
                break;
            case DoorSlider:
                DrawSlider(painter, cell, Fill("arccreate.station.doors",
                        L10N.GetString(DoorsKey + s_doorNames[(int)_station.Doors] + ".short")),
                    (int)_station.Doors / (DoorControls.Count - 1.0f));
                break;
            case BuildButton:
                DrawButton(painter, cell,
                    L10N.GetString(KeyPrefix + (_strip.Shown == null ? "create_train" : "disassemble_train")),
                    FindRefusal() == null);
                break;
            case ScheduleButton:
                DrawButton(painter, cell, L10N.GetString(KeyPrefix +
                    (_station.Status.IsAutomatic ? "remove_auto_schedule" : "remove_schedule")));
                break;
            case AssembleButton:
                DrawButton(painter, cell, L10N.GetString(KeyPrefix + "assemble_train"));
                break;
            case CancelButton:
                DrawButton(painter, cell, L10N.GetString(KeyPrefix + "cancel"));
                break;
        }
    }

    private void WriteLines()
    {
        _lines.Clear();
        _lineTops.Clear();
        _textHeight = 0.0f;
        if (!IsAssembling)
        {
            if (FindRefusal() is { Length: > 0 } refusal)
                Write(L10N.GetString(KeyPrefix + refusal) + " " + L10N.GetString(KeyPrefix + refusal + "_1"));
            return;
        }

        if (_station.Error is { } error)
        {
            Write(L10N.GetString(KeyPrefix + "failed"));
            if (_station.FailedCarriage > 0)
                Write(Fill(KeyPrefix + "carriage_number", _station.FailedCarriage.ToString()));
            Write(AssemblyErrors.Describe(error));
            Write(L10N.GetString(KeyPrefix + "retry"));
            return;
        }

        int bogeys = _station.FindArea()?.Bogeys.Count ?? 0;
        string count = bogeys == 0 ? "no_bogeys" : bogeys == 1 ? "one_bogey" : "more_bogeys";
        Write(Fill(KeyPrefix + count, bogeys.ToString()));
        Write(L10N.GetString(KeyPrefix + "how_to"));
        Write(L10N.GetString(KeyPrefix + "how_to_1"));
        Write(L10N.GetString(KeyPrefix + "how_to_2"));
    }

    private void Write(string text)
    {
        WrappedText.Write(text, (int)(Width - Inset * 2.0f), _lines);
        for (; _lineTops.Count < _lines.Count; _textHeight += TextLine)
            _lineTops.Add(_textHeight);
        _textHeight += Gap;
    }

    private string FindRefusal()
    {
        if (_station.Target.Pick.CurveTarget != null)
            return "no_assembly_curve";
        if (_station.FindArea() == null)
            return "no_assembly_diagonal";
        if (_strip.IsLeaving || _strip.Shown != null && !_station.Status.IsPresent)
            return "";
        return _strip.Shown != null && !_station.Status.CanDisassemble ? "train_not_aligned" : null;
    }

    private void Follow()
    {
        ShowTrain();
        if (_wasAssembling == IsAssembling)
            return;
        _wasAssembling = IsAssembling;
        FocusOn(IsAssembling ? AssembleButton : BuildButton, 0);
        UpdateTooltips();
    }

    private void ShowTrain()
    {
        Train imminent = _station?.Status.Train is { } id and not 0L ? Railway.Client.Trains.Find(id) : null;
        bool hadTrain = Train != null;
        _strip.Tick(imminent, _station?.Status.IsPresent == true, Width - Inset * 2.0f);
        if (hadTrain != (Train != null))
            UpdateTooltips();
    }

    private void SetLook(int look)
    {
        if (Train is not { } train || look < 0 || look >= TrainLooks.Count || look == train.Look)
            return;
        train.Look = look;
        Send(StationPackets.WriteTrain(_pos, train.Name, look));
        Play(SoundEvents.UIScroll);
    }

    private void SetDoors(int doors)
    {
        if (doors is < 0 or >= DoorControls.Count || doors == (int)_station.Doors)
            return;
        _station.SetDoors((DoorControl)doors);
        Send(StationPackets.WriteDoors(_pos, (DoorControl)doors));
        Play(SoundEvents.UIScroll);
    }

    private void Do(StationAction action)
    {
        Send(StationPackets.WriteAction(_pos, action));
        Play(SoundEvents.UIPress);
    }

    private static string GetTrainName(Train train)
    {
        return train.Name.Length > 0 ? train.Name : L10N.GetString("create.train.unnamed");
    }
}
