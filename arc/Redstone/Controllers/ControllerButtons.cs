namespace ArcCreate.Redstone.Controllers;

internal static class ControllerButtons
{
    internal const int Count = 6;

    private static readonly string[] s_nameKeys =
    {
        "arccreate.controller.forward", "arccreate.controller.back", "arccreate.controller.left",
        "arccreate.controller.right", "arccreate.controller.jump", "arccreate.controller.sneak"
    };

    internal static string GetNameKey(int button) => s_nameKeys[button];

    internal static bool IsDown(int buttons, int button) => (buttons & 1 << button) != 0;
}
