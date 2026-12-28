using System;
using Arc.Api.Client.Networking;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Worlds;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Components.Keyboard;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Platform;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens.Boards;

internal abstract class BoardScene : UILegacyScene
{
    protected const float Inset = 9.0f;
    protected const float LineHeight = 12.0f;
    protected const float TextRise = 4.0f;
    protected const uint SoftLabel = 0xFF606060;
    private const uint HintColour = 0xFFA0A0A0;
    private const double Reach = 8.0;
    private const float FocusEdge = 1.5f;
    private const float HintInset = 5.0f;
    private const int HoldDelay = 6;
    private const int FastRepeats = 15;
    private const int FastStep = 10;

    private BoardCell _focus = new(BoardCells.None, 0, 0.0f, 0.0f, 0.0f, 0.0f);
    private int _typed = BoardCells.None;
    private int _typingLimit;
    private int _held;
    private int _repeats;
    private int _leastHeight;
    private (int Viewport, int Width, int Height, int Bar) _area;

    protected BoardScene(int pad, UILayer layer) : base(pad, layer)
    {
    }

    protected BoardCells Cells { get; } = new();
    protected BoardPen Pen { get; } = new();
    protected BoardCell Focus => _focus;
    protected float PanelX { get; private set; }
    protected float PanelY { get; private set; }
    protected float PanelWidth { get; private set; }
    protected float PanelHeight { get; private set; }
    protected float Left => PanelX + Inset;
    protected float Right => PanelX + PanelWidth - Inset;
    protected bool IsSmall => Frame.Compact();
    protected float RoomHeight => Frame.Bottom - 2.0f * CompactMargin;
    protected int Step => _repeats > FastRepeats ? FastStep : 1;
    protected LocalPlayer Player => Minecraft.GetInstance().LocalPlayers[PlayerId];

    public override bool InputBlocked() => _typed != BoardCells.None;

    public override void HandleDestroy() => KeyboardDock.Destroy(GetCallbackUniqueId());

    public override bool Measure()
    {
        (int, int, int, int) area = (Frame.Viewport, Frame.AreaWidth, Frame.AreaHeight, Frame.TopBar);
        if (area != _area)
        {
            _area = area;
            _leastHeight = _leastHeight == 0 ? Frame.MinHeight : _leastHeight;
            Frame.MinHeight = _leastHeight;
            PanelHeight = 0.0f;
            return true;
        }

        float missing = PanelHeight - RoomHeight;
        if (missing <= 0.0f)
            return false;
        Frame.MinHeight = Frame.Height + (int)MathF.Ceiling(missing);
        return true;
    }

    public override void Tick()
    {
        base.Tick();
        if (InputBlocked() && KeyboardDock.IsOpen)
            WatchText(_typed, KeyboardDock.Text);
    }

    public override bool HandleAction(int action, bool repeat, bool pressed, ref bool handled)
    {
        handled = true;
        if (!pressed)
            return true;
        if (!repeat)
            _repeats = 0;
        else
            _repeats++;
        switch ((ControllerActionId)action)
        {
            case ControllerActionId.MenuLeft:
                Move(-1, 0);
                break;
            case ControllerActionId.MenuRight:
                Move(1, 0);
                break;
            case ControllerActionId.MenuUp:
                Move(0, -1);
                break;
            case ControllerActionId.MenuDown:
                Move(0, 1);
                break;
            case ControllerActionId.MenuPageUp:
            case ControllerActionId.MenuLeftScroll:
                Turn(-1);
                break;
            case ControllerActionId.MenuPageDown:
            case ControllerActionId.MenuRightScroll:
                Turn(1);
                break;
            case ControllerActionId.MenuOk:
                Press(_focus, BoardPress.Use, repeat);
                break;
            case ControllerActionId.MenuX:
                Press(_focus, BoardPress.Third, repeat);
                break;
            case ControllerActionId.MenuY:
                Press(_focus, BoardPress.Fourth, repeat);
                break;
        }

        return true;
    }

    public override bool PointerOnControl(float x, float y) => Cells.FindAt(x, y) != BoardCells.None;

    public override void PointerMoved(float x, float y)
    {
        int cell = InputBlocked() ? BoardCells.None : Cells.FindAt(x, y);
        if (cell != BoardCells.None)
            SetFocus(Cells[cell]);
    }

    public override void PointerPressed(float x, float y)
    {
        _held = 0;
        _repeats = 0;
        int cell = InputBlocked() ? BoardCells.None : Cells.FindAt(x, y);
        if (cell == BoardCells.None)
            return;
        SetFocus(Cells[cell]);
        SlideTo(_focus, (x - _focus.X) / _focus.Width);
        Press(_focus, BoardPress.Use, false);
    }

    public override void PointerHeld(float x, float y)
    {
        if (!InputBlocked() && _focus.Y <= y && y < _focus.Bottom)
            SlideTo(_focus, (x - _focus.X) / _focus.Width);
        if (InputBlocked() || !_focus.Contains(x, y) || ++_held <= HoldDelay || _held % 2 != 0)
            return;
        _repeats++;
        Press(_focus, BoardPress.Use, true);
    }

    public override void PointerReleased() => _held = 0;

    public override void PointerWheel(int steps)
    {
        if (!InputBlocked())
            Scroll(-steps);
    }

    public override void Draw(MenuPainter painter)
    {
        Cells.Clear();
        Arrange();
        KeepFocus();
        MenuLegacyArt.Panel(painter, PanelX, PanelY, PanelX + PanelWidth, PanelY + PanelHeight, 1.0f);
        DrawBoard(painter);
        Pen.DrawItems();
        DrawOver(painter);
        Pen.DrawCounts(painter);
    }

    protected abstract void Arrange();

    protected abstract void DrawBoard(MenuPainter painter);

    protected abstract void Press(BoardCell cell, BoardPress press, bool isHeld);

    protected virtual void DrawOver(MenuPainter painter)
    {
    }

    protected virtual void Scroll(int rows)
    {
    }

    protected virtual void Turn(int pages)
    {
    }

    protected virtual bool Nudge(BoardCell cell, int steps) => false;

    protected virtual void SlideTo(BoardCell cell, float share)
    {
    }

    protected virtual bool ScrollPast(BoardCell from, int down) => false;

    protected virtual bool CanMove(BoardCell from, BoardCell to) => true;

    protected virtual void WatchText(int kind, string text)
    {
    }

    protected virtual void TakeText(int kind, string text)
    {
    }

    protected static string Fill(string key, string value)
    {
        return L10N.GetString(key).Replace("%1$s", value, StringComparison.Ordinal);
    }

    protected bool IsInReach(BlockPos pos)
    {
        return Player is { } player && pos.DistSqr(player.X, player.Y, player.Z) <= Reach * Reach;
    }

    protected void PlacePanel(float width, float height)
    {
        PanelWidth = width;
        PanelHeight = height;
        PanelX = MathF.Floor((Frame.Width - width) / 2.0f);
        PanelY = MathF.Floor(CompactTop(height));
    }

    protected bool IsFocused(BoardCell cell) => _focus.Is(cell.Kind, cell.Index);

    protected void FocusOn(int kind, int index) => _focus = _focus with { Kind = kind, Index = index };

    protected void DrawFocus(MenuPainter painter, int kind)
    {
        if (_focus.Kind == kind)
            MenuLegacyArt.Selector(painter, _focus.X - FocusEdge, _focus.Y - FocusEdge, _focus.Right + FocusEdge,
                _focus.Bottom + FocusEdge, 1.0f);
    }

    protected void DrawButton(MenuPainter painter, BoardCell cell, string label, bool isEnabled = true)
    {
        List.Art.Button(painter, cell.X, cell.Y, cell.Right, cell.Bottom, IsFocused(cell), isEnabled, label, 1.0f);
    }

    protected void DrawSlider(MenuPainter painter, BoardCell cell, string label, float share)
    {
        List.Art.Slider(painter, cell.X, cell.Y, cell.Width, cell.Height, share, IsFocused(cell), true, label, 1.0f);
    }

    protected void DrawField(MenuPainter painter, BoardCell cell, string text, string hint)
    {
        bool isTyping = _typed == cell.Kind;
        MenuLegacyList.TextField(painter, cell.X, cell.Y, cell.Right, cell.Bottom, text, isTyping || IsFocused(cell),
            1.0f);
        if (text.Length == 0 && !isTyping)
            painter.Text(painter.Trim(hint, (int)(cell.Width - 2.0f * HintInset)), (int)(cell.X + HintInset),
                (int)(cell.MiddleY - TextRise), HintColour, true);
    }

    protected void DrawLine(MenuPainter painter, string text, float x, float y, float room,
        uint? colour = null)
    {
        painter.Text(painter.Trim(text, (int)room), (int)x, (int)y, colour ?? MenuLegacyArt.DefaultLabel, false);
    }

    protected void RequestText(int kind, string title, string text, int limit)
    {
        _typed = kind;
        _typingLimit = limit;
        uint busy = KeyboardDock.RequestKeyboard(title, text, (uint)PlayerId, (uint)limit, TextReturned,
            GetCallbackUniqueId(), KeyboardMode.KeyboardMode0);
        if (busy != 0)
            _typed = BoardCells.None;
    }

    protected void SetPrompts(string use, string third, string fourth, string left = null, string right = null)
    {
        ConsoleUIController.Instance.SetTooltips((uint)PlayerId, use, StringId.TooltipsBack, third, fourth, null, null,
            left, right, null, null, null, null, null, null, null, null, false, false);
    }

    protected bool Send((Identifier Channel, PacketByteBuf Buffer) packet)
    {
        if (packet.Buffer.WriterIndex() > PacketSize.Largest)
        {
            PadMessages.Show(PlayerId, "arccreate.too_much_data");
            return false;
        }

        Player?.PacketListener?.Send(ClientPlayNetworking.CreateC2SPacket(packet.Channel, packet.Buffer));
        return true;
    }

    protected static void Play(SoundEvent sound) => ConsoleUIController.Instance.PlayUISFX(sound);

    private static int TextReturned(object context, bool accepted)
    {
        ConsoleUIController.Instance.EnterCallbackIdCriticalSection();
        if (ConsoleUIController.Instance.GetSceneFromCallbackId((uint)context) is BoardScene scene)
            scene.FinishText(accepted);
        ConsoleUIController.Instance.LeaveCallbackIdCriticalSection();
        return 0;
    }

    private void FinishText(bool accepted)
    {
        int kind = _typed;
        _typed = BoardCells.None;
        if (!accepted)
            return;
        var typed = new char[_typingLimit + 1];
        KeyboardDock.GetText(typed, _typingLimit);
        int length = Array.IndexOf(typed, '\0');
        TakeText(kind, new string(typed, 0, length < 0 ? _typingLimit : length).Trim());
    }

    private void Move(int across, int down)
    {
        if (across != 0 && Nudge(_focus, across * Step))
            return;
        if (down != 0 && ScrollPast(_focus, down))
        {
            Cells.Clear();
            Arrange();
            KeepFocus();
        }

        int next = Cells.FindNext(_focus, across, down);
        if (next != BoardCells.None && CanMove(_focus, Cells[next]))
            SetFocus(Cells[next]);
    }

    private void SetFocus(BoardCell cell)
    {
        bool isSame = _focus.Is(cell.Kind, cell.Index);
        _focus = cell;
        if (isSame)
            return;
        Play(SoundEvents.UIFocus);
        UpdateTooltips();
    }

    private void KeepFocus()
    {
        int cell = Cells.Find(_focus.Kind, _focus.Index);
        if (cell != BoardCells.None)
        {
            _focus = Cells[cell];
            return;
        }

        cell = Cells.FindNearest(_focus);
        if (cell == BoardCells.None)
            return;
        _focus = Cells[cell];
        UpdateTooltips();
    }
}
