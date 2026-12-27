using Arc.Api.Client.Event.Lifecycle;
using ArcCreate.Rendering;
using ArcCreate.Screens;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Players;
using ConsolesForever.Platform;

namespace ArcCreate.Ponder.Menus;

internal static class PonderButton
{
    private const int PlacesFromRight = 4;
    private const int ShownTicks = 120;

    private static readonly HudButton s_button = new(GuiSheet.GetIcon(3, 9), PlacesFromRight);

    private static string s_held;
    private static int s_ticksLeft;

    internal static void Register() => ClientTickEvents.EndClientTick.Register(Check);

    internal static bool Press(MenuRect area, float x, float y)
    {
        if (!s_button.Contains(area, x, y))
            return false;
        PonderKey.Open(s_button.Player);
        return true;
    }

    internal static void Draw(Minecraft game) => s_button.Draw(game);

    private static void Check(Minecraft game)
    {
        s_button.Player = null;
        foreach (LocalPlayer player in game.LocalPlayers)
            if (player is { UserIndex: >= 0 } && C4JInput.Instance.UsesTouch(player.UserIndex))
                Watch(player);
    }

    private static void Watch(LocalPlayer player)
    {
        string held = PonderKey.FindHeld(player);
        if (held != s_held)
            s_ticksLeft = ShownTicks;
        s_held = held;
        if (held != null && s_ticksLeft > 0 && --s_ticksLeft > 0)
            s_button.Player = player;
    }
}
