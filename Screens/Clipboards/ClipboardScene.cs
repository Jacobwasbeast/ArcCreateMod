using System;
using System.Collections.Generic;
using System.Globalization;
using Arc.Api.Client.Networking;
using Arc.Api.Networking;
using ArcCreate.Equipment.Clipboards;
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

namespace ArcCreate.Screens.Clipboards;

internal sealed class ClipboardScene : UILegacyScene
{
    private const int None = -1;
    private const double Reach = 10.0;
    private const float DragStart = 4.0f;
    private const float WheelStep = 12.0f;
    private const float CheckWidth = 12.0f;
    private const string EditPrompt = "tooltip.arccreate.write";
    private const string CheckPrompt = "tooltip.arccreate.check";
    private const string UncheckPrompt = "tooltip.arccreate.uncheck";
    private const string ErasePrompt = "tooltip.arccreate.erase_checked";

    private readonly ClipboardRequest _request;
    private readonly ClipboardRows _rows = new();
    private readonly MenuLegacyArt _art = new();
    private ClipboardPages _pages;
    private int _revision;
    private int _focus;
    private int _typedRow = None;
    private int _nextRow = None;
    private float _scroll;
    private float _pointerX = None;
    private float _pointerY = None;
    private float _pressY;
    private float _pressScroll;
    private bool _isPressed;
    private bool _isDragging;
    private (int Page, int Count) _shownPage;
    private string _pageText = "";

    internal ClipboardScene(int pad, UILayer layer, ClipboardRequest request) : base(pad, layer)
    {
        _request = request;
        _pages = new ClipboardPages(request.Content, request.Content?.Page ?? 0);
        _revision = Clipboard?.Revision ?? 0;
        if (IsTypist && _pages.Entries.Count == 0)
            _nextRow = 0;
    }

    private LocalPlayer Player => Minecraft.GetInstance().LocalPlayers[PlayerId];

    private ClipboardBlockEntity Clipboard =>
        _request.Pos is { } pos ? Player?.Level.GetBlockEntity(pos) as ClipboardBlockEntity : null;

    private List<ClipboardEntry> Entries => _pages.Entries;
    private ClipboardEntry Current => _focus >= 0 && _focus < Entries.Count ? Entries[_focus] : null;
    private bool IsTypist => C4JInput.Instance.UsesKeyboard(PlayerId);
    private bool IsTyping => _typedRow >= 0;
    private int Last => _pages.IsReadOnly ? Entries.Count - 1 : Entries.Count;

    private bool IsOnCheck
    {
        get
        {
            var sheet = new ClipboardSheet(Frame);
            return sheet.IsOnList(_pointerX, _pointerY) && _pointerX < sheet.ListLeft + CheckWidth;
        }
    }

    public override int GetSceneType() => CreateScreens.ClipboardId;

    public override bool InputBlocked() => IsTyping;

    public override void HandleDestroy() => KeyboardDock.Destroy(GetCallbackUniqueId());

    public override void Tick()
    {
        base.Tick();
        if (Player == null || _request.Pos is { } pos && (Clipboard == null || !IsNear(pos)))
        {
            NavigateBack();
            return;
        }

        if (Clipboard is { } clipboard && clipboard.Revision != _revision)
        {
            _revision = clipboard.Revision;
            if (clipboard.LastEditor != Player.GetUUID())
                Reload(clipboard.Content);
        }

        if (_nextRow < 0 || !HasFocus(PlayerId))
            return;
        int next = _nextRow;
        _nextRow = None;
        Write(next, true);
    }

    public override void UpdateTooltips()
    {
        ClipboardEntry focused = Current;
        string check = focused == null ? null : focused.IsChecked ? UncheckPrompt : CheckPrompt;
        string select = _pages.IsReadOnly || focused != null && IsOnCheck ? check : _focus < 0 ? null : EditPrompt;
        ConsoleUIController.Instance.SetTooltips((uint)PlayerId, select, StringId.TooltipsBack,
            select == check ? null : check,
            _pages.HasChecked && !_pages.IsReadOnly ? ErasePrompt : null, null, null,
            _pages.HasPrevious ? StringId.TooltipsPreviousPage : null,
            !_pages.HasNext ? null : _pages.IsLast ? StringId.TooltipsAddPage : StringId.TooltipsNextPage, null, null,
            null, null, null, null, null, null, false, false);
    }

    public override bool HandleAction(int action, bool repeat, bool pressed, ref bool handled)
    {
        handled = true;
        if (!pressed && !repeat)
            return true;
        switch ((ControllerActionId)action)
        {
            case ControllerActionId.MenuUp:
                Focus(Math.Max(_focus - 1, 0));
                break;
            case ControllerActionId.MenuDown:
                Focus(Math.Min(_focus + 1, Last));
                break;
            case ControllerActionId.MenuLeft:
            case ControllerActionId.MenuLeftScroll:
                Turn(-1);
                break;
            case ControllerActionId.MenuRight:
            case ControllerActionId.MenuRightScroll:
                Turn(1);
                break;
            case ControllerActionId.MenuOk when !repeat:
                if (_pages.IsReadOnly)
                    Check(_focus);
                else
                    Write(_focus);
                break;
            case ControllerActionId.MenuX when !repeat:
                Check(_focus);
                break;
            case ControllerActionId.MenuY when !repeat:
                Erase();
                break;
        }

        return true;
    }

    public override bool PointerOnControl(float x, float y)
    {
        var sheet = new ClipboardSheet(Frame);
        return sheet.IsOnButton(x, y) || sheet.IsOnArrow(x, y, true) && _pages.HasNext ||
               sheet.IsOnArrow(x, y, false) && _pages.HasPrevious || FindRow(sheet, x, y) >= 0;
    }

    public override void PointerMoved(float x, float y)
    {
        _pointerX = x;
        _pointerY = y;
        if (IsTyping)
            return;
        int row = FindRow(new ClipboardSheet(Frame), x, y);
        if (row >= 0 && row != _focus)
        {
            _focus = row;
            ConsoleUIController.Instance.PlayUISFX(SoundEvents.UIFocus);
        }

        UpdateTooltips();
    }

    public override void PointerPressed(float x, float y)
    {
        if (IsTyping && !IsTypist)
            return;
        KeepTyped();
        PointerMoved(x, y);
        _isPressed = true;
        _isDragging = false;
        _pressY = y;
        _pressScroll = _scroll;
        if (!C4JInput.Instance.UsesTouch(PlayerId))
            Press(x, y);
    }

    public override void PointerHeld(float x, float y)
    {
        if (!_isPressed || !C4JInput.Instance.UsesTouch(PlayerId))
            return;
        _isDragging |= Math.Abs(y - _pressY) > DragStart;
        if (_isDragging)
            ScrollTo(_pressScroll + _pressY - y);
        _pointerX = x;
        _pointerY = y;
    }

    public override void PointerReleased()
    {
        bool wasPressed = _isPressed && !_isDragging;
        _isPressed = false;
        if (!C4JInput.Instance.UsesTouch(PlayerId))
            return;
        if (wasPressed)
            Press(_pointerX, _pointerY);
        _pointerX = None;
    }

    public override void PointerWheel(int steps)
    {
        if (IsTyping)
            return;
        float before = _scroll;
        ScrollTo(_scroll - Math.Sign(steps) * WheelStep);
        if (_scroll == before)
            Turn(-Math.Sign(steps));
    }

    public override void Draw(MenuPainter painter)
    {
        var sheet = new ClipboardSheet(Frame);
        var drawer = new ClipboardPainter(painter, sheet, _art);
        int typedRow = IsTyping && KeyboardDock.IsOpen ? _typedRow : None;
        _rows.Measure(Entries, typedRow, KeyboardDock.Text);
        if (IsTyping)
            Reveal(_typedRow);
        if (typedRow != None)
            sheet.DrawShade(painter);
        sheet.Draw(painter);
        drawer.DrawEntries(_pages, _rows, _scroll, IsTyping ? None : _focus, typedRow);
        drawer.DrawMore(_scroll > 0.0f, _scroll < MostScroll(sheet));
        drawer.DrawFooter(GetPageText(), _pages.HasPrevious, _pages.HasNext,
            sheet.IsOnArrow(_pointerX, _pointerY, false), sheet.IsOnArrow(_pointerX, _pointerY, true));
        if (!_pages.IsReadOnly)
            drawer.DrawEraseButton(sheet.IsOnButton(_pointerX, _pointerY), _pages.HasChecked);
    }

    public override void Destroy()
    {
        if (!_pages.IsReadOnly)
            Send();
        _art.Destroy();
        base.Destroy();
    }

    private static int TextReturned(object context, bool accepted)
    {
        ConsoleUIController.Instance.EnterCallbackIdCriticalSection();
        if (ConsoleUIController.Instance.GetSceneFromCallbackId((uint)context) is ClipboardScene scene)
            scene.AcceptText(accepted);
        ConsoleUIController.Instance.LeaveCallbackIdCriticalSection();
        return 0;
    }

    private string GetPageText()
    {
        (int, int) shown = (_pages.Page + 1, _pages.Count);
        if (shown == _shownPage)
            return _pageText;
        _shownPage = shown;
        _pageText = L10N.GetString(StringId.BookPage)
            .Replace("%1$s", shown.Item1.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal)
            .Replace("%2$s", shown.Item2.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal);
        return _pageText;
    }

    private bool IsNear(BlockPos pos) => pos.DistSqr(Player.X, Player.Y, Player.Z) <= Reach * Reach;

    private void Reload(ClipboardContent content)
    {
        _typedRow = None;
        _nextRow = None;
        KeyboardDock.Destroy(GetCallbackUniqueId());
        _pages = new ClipboardPages(content, _pages.Page);
        _focus = Math.Min(_focus, Last);
        UpdateTooltips();
    }

    private void AcceptText(bool isAccepted)
    {
        if (!IsTyping)
            return;
        string text = Entries[_typedRow].Text;
        if (isAccepted)
        {
            var letters = new char[ClipboardEntry.LongestText + 1];
            KeyboardDock.GetText(letters, ClipboardEntry.LongestText);
            int length = Array.IndexOf(letters, '\0');
            text = new string(letters, 0, length < 0 ? letters.Length : length);
        }

        Keep(text, isAccepted && IsTypist);
    }

    private void KeepTyped()
    {
        if (!IsTyping)
            return;
        string text = KeyboardDock.Text;
        int row = _typedRow;
        _typedRow = None;
        KeyboardDock.Destroy(GetCallbackUniqueId());
        _typedRow = row;
        Keep(text, false);
    }

    private void Keep(string text, bool goesOn)
    {
        int row = _typedRow;
        _typedRow = None;
        while (text.Length > 0 && !_rows.Fits(Entries, row, text))
            text = text[..^1];
        ClipboardEntry entry = Entries[row];
        entry.Text = text;
        if (entry.IsBlank)
            Entries.RemoveAt(row);
        else if (goesOn && _rows.Fits(Entries, Entries.Count, " "))
            _nextRow = row + 1;
        _focus = Math.Min(goesOn && !entry.IsBlank ? row + 1 : row, Last);
        SendBlock();
        UpdateTooltips();
    }

    private void Press(float x, float y)
    {
        var sheet = new ClipboardSheet(Frame);
        int row = FindRow(sheet, x, y);
        if (sheet.IsOnButton(x, y))
            Erase();
        else if (sheet.IsOnArrow(x, y, true))
            Turn(1);
        else if (sheet.IsOnArrow(x, y, false))
            Turn(-1);
        else if (row >= 0 && row < Entries.Count && (x < sheet.ListLeft + CheckWidth || _pages.IsReadOnly))
            Check(row);
        else if (row >= 0)
            Write(row);
    }

    private int FindRow(ClipboardSheet sheet, float x, float y)
    {
        if (!sheet.IsOnList(x, y))
            return None;
        int row = _rows.Find(y - sheet.ListTop + _scroll, Entries.Count);
        return row <= Last ? row : None;
    }

    private void Focus(int row)
    {
        if (row == _focus || row < 0)
            return;
        _focus = row;
        Reveal(row);
        ConsoleUIController.Instance.PlayUISFX(SoundEvents.UIFocus);
        UpdateTooltips();
    }

    private void Reveal(int row)
    {
        float top = _rows.GetTop(row);
        float bottom = top + (row < Entries.Count ? _rows.GetHeight(row) : ClipboardRows.LineHeight);
        float height = new ClipboardSheet(Frame).ListHeight;
        ScrollTo(Math.Min(top, Math.Max(_scroll, bottom - height)));
    }

    private void ScrollTo(float scroll) => _scroll = Math.Clamp(scroll, 0.0f, MostScroll(new ClipboardSheet(Frame)));

    private float MostScroll(ClipboardSheet sheet)
    {
        float height = _rows.GetTop(Entries.Count) + (_pages.IsReadOnly || IsTyping ? 0.0f : ClipboardRows.LineHeight);
        return Math.Max(height - sheet.ListHeight, 0.0f);
    }

    private void Turn(int step)
    {
        if (!_pages.Turn(step))
            return;
        _focus = 0;
        _scroll = 0.0f;
        ConsoleUIController.Instance.PlayUISFX(SoundEvents.UIFocus);
        UpdateTooltips();
    }

    private void Check(int row)
    {
        if (row < 0 || row >= Entries.Count)
            return;
        ClipboardEntry entry = Entries[row];
        entry.IsChecked = !entry.IsChecked;
        ConsoleUIController.Instance.PlayUISFX(entry.IsChecked
            ? CreateClipboards.CheckSound
            : CreateClipboards.EraseSound);
        SendBlock();
        UpdateTooltips();
    }

    private void Erase()
    {
        if (!_pages.EraseChecked())
            return;
        _focus = Math.Min(_focus, Last);
        _scroll = 0.0f;
        ConsoleUIController.Instance.PlayUISFX(SoundEvents.UIPress);
        SendBlock();
        UpdateTooltips();
    }

    private void Write(int row, bool isNew = false)
    {
        if (row < 0 || _pages.IsReadOnly)
            return;
        if (row >= Entries.Count || isNew)
        {
            if (!_rows.Fits(Entries, Entries.Count, " "))
                return;
            if (!_pages.HasRoom)
            {
                PadMessages.Show(PlayerId, "arccreate.too_much_data");
                return;
            }

            isNew = true;
            Entries.Insert(row, new ClipboardEntry(""));
        }

        _focus = row;
        _typedRow = row;
        uint busy = KeyboardDock.RequestKeyboard(L10N.GetString("block.create.clipboard"), Entries[row].Text,
            (uint)PlayerId, ClipboardEntry.LongestText, TextReturned, GetCallbackUniqueId(),
            KeyboardMode.KeyboardMode0);
        if (busy == 0)
            return;
        _typedRow = None;
        if (isNew)
            Entries.RemoveAt(row);
    }

    private void SendBlock()
    {
        if (_request.Pos != null)
            Send();
    }

    private void Send()
    {
        if (Player?.PacketListener == null)
            return;
        ClipboardContent content = _pages.Collect();
        PacketByteBuf edit = _request.Pos is { } pos
            ? ClipboardChannel.WriteEdit(content, pos)
            : ClipboardChannel.WriteEdit(content, _request.Slot);
        if (edit.WriterIndex() <= PacketSize.Largest)
            ClientPlayNetworking.Send(Player.PacketListener, ClipboardChannel.Edit, edit);
    }
}
