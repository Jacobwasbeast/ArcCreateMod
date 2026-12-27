using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Core;
using ConsolesForever.Platform;

namespace ArcCreate.Rendering.Schematics;

internal sealed class PressedButton
{
    private const int HoldDelay = 8;
    private const int RepeatTicks = 4;

    private readonly int _pad;
    private readonly ControllerActionId _action;
    private int _heldTicks;
    private bool _isTaken;

    internal PressedButton(int pad, ControllerActionId action)
    {
        _pad = pad;
        _action = action;
    }

    internal bool IsDown => _heldTicks > 0;
    internal bool IsPressed { get; private set; }
    internal bool IsRepeated { get; private set; }

    internal void Tick()
    {
        bool isDown = !ConsoleUIController.Instance.GetMenuDisplayed(_pad) &&
                      C4JInput.Instance.ButtonDown(_pad, (byte)_action);
        _heldTicks = isDown ? _heldTicks + 1 : 0;
        _isTaken &= isDown;
        IsPressed = _heldTicks == 1;
        IsRepeated = _heldTicks > HoldDelay && _heldTicks % RepeatTicks == 0;
    }

    internal bool Take()
    {
        bool isNew = !_isTaken;
        _isTaken = true;
        return isNew;
    }
}
