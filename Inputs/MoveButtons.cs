using ConsolesForever.Client.Input;
using ConsolesForever.Core;
using ConsolesForever.Platform;

namespace ArcCreate.Inputs;

internal static class MoveButtons
{
    internal const int Forward = 0;
    internal const int Back = 1;
    internal const int Left = 2;
    internal const int Right = 3;
    internal const int Jump = 4;
    internal const int Sneak = 5;
    internal const int Count = 6;

    private const float StickPress = 0.5f;

    internal static bool IsDown(int buttons, int button) => (buttons & 1 << button) != 0;

    internal static int Read(int pad)
    {
        C4JInput device = C4JInput.Instance;
        float strafe = device.GetJoypadStickLX(pad, true);
        float forward = device.GetJoypadStickLY(pad, true);
        return Bit(forward > StickPress, Forward) | Bit(forward < -StickPress, Back) |
               Bit(strafe < -StickPress, Left) | Bit(strafe > StickPress, Right) |
               Bit(device.ButtonDown(pad, (byte)ControllerActionId.Jump), Jump) |
               Bit(device.ButtonDown(pad, (byte)ControllerActionId.Sneak), Sneak);
    }

    internal static void Take(Input input)
    {
        input.MovementReady = false;
        input.MoveStrafe = 0.0f;
        input.MoveForward = 0.0f;
        input.Up = input.Down = input.Left = input.Right = false;
        input.Jumping = false;
        input.Sneaking = false;
        input.Swimming = false;
    }

    private static int Bit(bool isDown, int button) => isDown ? 1 << button : 0;
}
