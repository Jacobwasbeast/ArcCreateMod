namespace ArcCreate.Redstone.Controllers;

internal static class ControllerButtons
{
    private static readonly string[] s_nameKeys =
    {
        "arccreate.controller.forward", "arccreate.controller.back", "arccreate.controller.left",
        "arccreate.controller.right", "arccreate.controller.jump", "arccreate.controller.sneak"
    };

    internal static string GetNameKey(int button) => s_nameKeys[button];
}
