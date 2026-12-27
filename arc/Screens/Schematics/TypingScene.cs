using System;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Components.Keyboard;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Platform;

namespace ArcCreate.Screens.Schematics;

internal abstract class TypingScene : PanelScene
{
    private const int NoRow = -1;

    private int _typingRow = NoRow;
    private int _limit;

    protected TypingScene(int pad, UILayer layer) : base(pad, layer)
    {
    }

    public override bool InputBlocked() => _typingRow != NoRow;

    public override void HandleDestroy() => KeyboardDock.Destroy(GetCallbackUniqueId());

    public override void Draw(MenuPainter painter)
    {
        bool isIdle = MenuLegacyArt.TouchIdle;
        MenuLegacyArt.TouchIdle = isIdle && !InputBlocked();
        base.Draw(painter);
        MenuLegacyArt.TouchIdle = isIdle;
    }

    protected void RequestText(int row, string title, string text, int limit)
    {
        _typingRow = row;
        _limit = limit;
        if (KeyboardDock.RequestKeyboard(title, text, (uint)PlayerId, (uint)limit, TextReturned,
                GetCallbackUniqueId(), KeyboardMode.KeyboardMode0) != 0)
            _typingRow = NoRow;
    }

    protected abstract void TakeText(int row, string text);

    private void Finish(bool isAccepted)
    {
        int row = _typingRow;
        _typingRow = NoRow;
        if (!isAccepted)
            return;
        var typed = new char[_limit + 1];
        KeyboardDock.GetText(typed, _limit);
        int length = Array.IndexOf(typed, '\0');
        TakeText(row, new string(typed, 0, length < 0 ? _limit : length).Trim());
    }

    private static int TextReturned(object context, bool isAccepted)
    {
        ConsoleUIController.Instance.EnterCallbackIdCriticalSection();
        if (ConsoleUIController.Instance.GetSceneFromCallbackId((uint)context) is TypingScene scene)
            scene.Finish(isAccepted);
        ConsoleUIController.Instance.LeaveCallbackIdCriticalSection();
        return 0;
    }
}
