using System;
using System.Collections.Generic;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Drawing;
using ArcCreate.Ponder.Levels;
using ArcCreate.Ponder.Playback;
using ArcCreate.Screens;
using ArcCreate.Screens.Boards;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Items;
using ConsolesForever.Platform;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcCreate.Ponder.Menus;

internal sealed class PonderScene : BoardScene
{
    private const int BarCell = 0;
    private const int PreviousCell = 1;
    private const int PlayCell = 2;
    private const int ReplayCell = 3;
    private const int NextCell = 4;
    private const int IndexCell = 5;
    private const int IconCell = 6;
    private const int Buttons = 5;
    private const float WidestPanel = 560.0f;
    private const float SlotSize = 18.0f;
    private const float TitleRoom = 22.0f;
    private const float SmallTitleRoom = 19.0f;
    private const float SmallInset = 6.0f;
    private const float BarHeight = 8.0f;
    private const float ButtonHeight = 20.0f;
    private const float SmallButtonHeight = 16.0f;
    private const float Gap = 4.0f;
    private const float SceneWidth = 430.0f;
    private const float SceneHeight = 262.0f;
    private const float NotchWidth = 2.0f;
    private const int Edge = 2;
    private const uint SkyTop = 0xFF4A5361;
    private const uint SkyBottom = 0xFF23262D;
    private const uint BarBack = 0xFF3A3A3A;
    private const uint BarFill = 0xFF6FBF4B;
    private const uint BarNotch = 0xFFFFFFFF;
    private const uint NextUp = 0xFFFFFF55;
    private const uint LoadingColour = 0xFFE0E0E0;

    private readonly PonderRequest _request;
    private readonly IReadOnlyList<PonderEntry> _entries;
    private readonly ItemInstance _item;
    private readonly WindowPainter _windows = new();
    private SceneLoad _load;
    private ScenePlayer _player;
    private int _index;
    private bool _isPaused;
    private float _pausedPartialTicks;
    private bool _wasOver;

    internal PonderScene(int pad, UILayer layer, PonderRequest request) : base(pad, layer)
    {
        _request = request;
        _entries = PonderBook.Get(request.Item);
        _item = new ItemInstance(Item.ByRegistryName(request.Item));
        FocusOn(PlayCell, 0);
        Show(request.First);
    }

    private bool IsStopped => _isPaused || _player is { IsOver: true };
    private float Room => IsSmall ? SmallInset : Inset;
    private float TitleHeight => IsSmall ? SmallTitleRoom : TitleRoom;
    private float ButtonRoom => IsSmall ? SmallButtonHeight : ButtonHeight;

    private MenuRect View => new()
    {
        X0 = (int)(PanelX + Room),
        X1 = (int)(PanelX + PanelWidth - Room),
        Y0 = (int)(PanelY + Room + TitleHeight),
        Y1 = (int)(PanelY + PanelHeight - Room - ButtonRoom - BarHeight - 2.0f * Gap)
    };

    public override int GetSceneType() => PonderScreens.SceneId;

    public override void Destroy()
    {
        Release();
        base.Destroy();
    }

    public override void Tick()
    {
        base.Tick();
        if (!HasFocus(PlayerId))
            return;
        if (_player == null)
        {
            Start();
            return;
        }

        if (_player.IsSeeking)
            _player.Tick();
        else if (!_isPaused)
            for (int i = 0; i < GameTicks.Elapsed; i++)
                _player.Tick();
        if (_player.IsOver == _wasOver)
            return;
        _wasOver = _player.IsOver;
        if (_wasOver && HasNext())
            FocusOn(NextCell, 0);
        UpdateTooltips();
    }

    public override void UpdateTooltips()
    {
        if (C4JInput.Instance.UsesTouch(PlayerId))
        {
            SetPrompts(null, null, null);
            return;
        }

        bool isMany = _entries.Count > 1;
        SetPrompts(StringId.TooltipsSelect,
            IsStopped ? "tooltip.arccreate.ponder_play" : "tooltip.arccreate.ponder_pause",
            "tooltip.arccreate.ponder_replay", isMany ? TooltipsComponent.GlyphOnly : null,
            isMany ? "tooltip.arccreate.ponder_scene" : null);
    }

    protected override void Arrange()
    {
        PlacePanel(MathF.Min(Frame.Width - 2.0f * CompactMargin, WidestPanel), RoomHeight);
        MenuRect view = View;
        Cells.Add(new BoardCell(BarCell, 0, view.X0, view.Y1 + Gap, view.X1 - view.X0, BarHeight));
        float width = MathF.Floor((view.X1 - view.X0 - (Buttons - 1) * Gap) / Buttons);
        for (int i = 0; i < Buttons; i++)
            Cells.Add(new BoardCell(PreviousCell + i, 0, view.X0 + i * (width + Gap),
                view.Y1 + 2.0f * Gap + BarHeight, width, ButtonRoom));
    }

    protected override void DrawBoard(MenuPainter painter)
    {
        DrawTitle(painter);
        MenuRect view = View;
        MenuLegacyArt.Recess(painter, view.X0 - Edge, view.Y0 - Edge, view.X1 + Edge, view.Y1 + Edge, 1.0f);
        painter.Gradient(view.X0, view.Y0, view.X1, view.Y1, SkyTop, SkyBottom);
        if (_player == null)
            painter.Centred(L10N.GetString("arccreate.ponder.loading"), (view.X0 + view.X1) / 2,
                (view.Y0 + view.Y1) / 2, LoadingColour, true);
        else
            DrawScene(painter, view);
        DrawBar(painter, Cells[Cells.Find(BarCell, 0)]);
        DrawControls(painter);
    }

    protected override void Press(BoardCell cell, BoardPress press, bool isHeld)
    {
        if (isHeld)
            return;
        int kind = press switch
        {
            BoardPress.Third => PlayCell,
            BoardPress.Fourth => ReplayCell,
            _ => cell.Kind
        };
        switch (kind)
        {
            case PreviousCell when _index > 0:
                Turn(-1);
                break;
            case NextCell when _index + 1 < _entries.Count:
                Turn(1);
                break;
            case ReplayCell:
                Play(SoundEvents.UIPress);
                Seek(0);
                SetPaused(false);
                break;
            case IndexCell:
                Play(SoundEvents.UIPress);
                if (_request.IsFromIndex)
                    NavigateBack();
                else
                    PonderScreens.OpenIndex(PlayerId, _request.Item);
                break;
            case PlayCell:
                Play(SoundEvents.UIPress);
                if (_player is { IsOver: true })
                    Seek(0);
                else
                    SetPaused(!_isPaused);
                break;
        }
    }

    protected override void Turn(int pages)
    {
        int next = Math.Clamp(_index + pages, 0, _entries.Count - 1);
        if (next == _index)
            return;
        Play(SoundEvents.UIPress);
        Show(next);
        UpdateTooltips();
    }

    protected override bool Nudge(BoardCell cell, int steps)
    {
        if (cell.Kind != BarCell || _player == null)
            return false;
        int goal = steps > 0 ? _player.Length : 0;
        foreach (int keyframe in _player.Keyframes)
        {
            if (steps > 0 && keyframe > _player.Time)
                goal = Math.Min(goal, keyframe);
            else if (steps < 0 && keyframe < _player.Time - ScenePlayer.KeyframeSlack)
                goal = Math.Max(goal, keyframe);
        }

        Seek(goal);
        return true;
    }

    protected override void SlideTo(BoardCell cell, float share)
    {
        if (cell.Kind == BarCell && _player != null)
            Seek((int)(Math.Clamp(share, 0.0f, 1.0f) * _player.Length));
    }

    private bool HasNext() => _player is { HasNext: true } && _index + 1 < _entries.Count;

    private void Show(int index)
    {
        Release();
        _index = index;
        _isPaused = false;
        _wasOver = false;
        _load = SceneLoad.Start(_entries[index].Structure);
    }

    private void Start()
    {
        if (_load is not { Structure: { } structure } || Player == null)
            return;
        _player = new ScenePlayer(Player.Level, structure, _entries[_index]);
        _load = null;
    }

    private void Release()
    {
        _player?.Dispose();
        _player = null;
    }

    private void Seek(int time)
    {
        if (_player == null || time == _player.Time)
            return;
        _player.SeekTo(time);
        _wasOver = false;
    }

    private void SetPaused(bool isPaused)
    {
        _isPaused = isPaused;
        _pausedPartialTicks = GameTicks.Partial;
        UpdateTooltips();
    }

    private void DrawTitle(MenuPainter painter)
    {
        float x = PanelX + Room;
        float y = PanelY + Room - 1.0f;
        Pen.Slot(painter, new BoardCell(IconCell, 0, x, y, SlotSize, SlotSize), false, _item, BoardPen.NoCount);
        string pages = _entries.Count > 1 ? _index + 1 + "/" + _entries.Count : "";
        float textX = x + SlotSize + Gap;
        float textY = y + SlotSize / 2.0f - TextRise;
        float room = PanelX + PanelWidth - Room - textX - painter.Width(pages) - Gap;
        string title = _player == null ? _item.GetHoverName() : L10N.GetString(SceneBuilder.TitleKey(_player.Id));
        DrawLine(painter, title, textX, textY, room);
        DrawLine(painter, pages, PanelX + PanelWidth - Room - painter.Width(pages), textY, painter.Width(pages) + 1);
    }

    private void DrawScene(MenuPainter painter, MenuRect view)
    {
        float scale = MathF.Min((view.X1 - view.X0) / SceneWidth, (view.Y1 - view.Y0) / SceneHeight);
        float partialTicks = _isPaused ? _pausedPartialTicks : GameTicks.Partial;
        Frame.Clip(view.X0, view.Y0, view.X1, view.Y1);
        _player.Draw(painter, (view.X0 + view.X1) / 2.0f, (view.Y0 + view.Y1) / 2.0f, scale, partialTicks);
        _windows.Draw(painter, PlayerId, _player.Stage, view, scale, partialTicks);
        if (_player.IsOver && HasNext())
            painter.Centred(L10N.GetString("arccreate.ponder.next_up"), (view.X0 + view.X1) / 2,
                view.Y1 - (int)LineHeight, NextUp, true);
        Frame.Unclip();
    }

    private void DrawBar(MenuPainter painter, BoardCell cell)
    {
        painter.Rect(cell.X, cell.Y, cell.Right, cell.Bottom, BarBack);
        if (_player is { Length: > 0 })
        {
            float share = Math.Min((float)_player.Time / _player.Length, 1.0f);
            painter.Rect(cell.X + 1.0f, cell.Y + 1.0f, cell.X + 1.0f + (cell.Width - 2.0f) * share,
                cell.Bottom - 1.0f, BarFill);
            for (int i = 0; i < _player.Keyframes.Count; i++)
            {
                float x = cell.X + (cell.Width - NotchWidth) * _player.Keyframes[i] / _player.Length;
                painter.Rect(x, cell.Y + 1.0f, x + NotchWidth, cell.Bottom - 1.0f, BarNotch);
            }
        }

        DrawFocus(painter, BarCell);
    }

    private void DrawControls(MenuPainter painter)
    {
        DrawControl(painter, PreviousCell, "arccreate.ponder.previous", _index > 0);
        DrawControl(painter, PlayCell, IsStopped ? "arccreate.ponder.play" : "arccreate.ponder.pause", true);
        DrawControl(painter, ReplayCell, "arccreate.ponder.replay", true);
        DrawControl(painter, NextCell, "arccreate.ponder.next", _index + 1 < _entries.Count);
        DrawControl(painter, IndexCell, "arccreate.ponder.more", true);
    }

    private void DrawControl(MenuPainter painter, int kind, string label, bool isEnabled)
    {
        DrawButton(painter, Cells[Cells.Find(kind, 0)], L10N.GetString(label), isEnabled);
    }
}
