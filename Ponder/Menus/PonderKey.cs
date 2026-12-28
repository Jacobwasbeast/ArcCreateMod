using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.KeyBindings;
using ArcCreate.Inputs;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Players;
using ConsolesForever.Items;
using ConsolesForever.Sounds;

namespace ArcCreate.Ponder.Menus;

internal static class PonderKey
{
    private const int ScancodeH = 11;
    private const int DPadUp = 7;

    private static KeyBinding s_binding;

    internal static void Register()
    {
        s_binding = KeyBindingHelper.RegisterKeyBinding(new KeyBinding("arccreate.ponder.key", ScancodeH, DPadUp,
            "category.arccreate"));
        ClientTickEvents.EndClientTick.Register(Tick);
    }

    internal static void Open(LocalPlayer player)
    {
        if (FindHeld(player) is not { } item)
            return;
        ConsoleUIController.Instance.PlayUISFX(SoundEvents.UIPress);
        PonderScreens.Open(player.UserIndex, item);
    }

    internal static string FindHeld(LocalPlayer player)
    {
        ItemInstance main = player.GetMainHandItem();
        return PonderBook.Find(main) ?? PonderBook.Find(player.GetOffhandItem());
    }

    private static void Tick(Minecraft game)
    {
        for (int pad = 0; pad < game.LocalPlayers.Length; pad++)
        {
            bool isPressed = false;
            while (s_binding.WasPressed(pad))
                isPressed = true;
            if (isPressed && game.Screen == null && game.LocalPlayers[pad] is { UserIndex: >= 0 } player &&
                player.IsAlive() && !FlightButtons.AreUsedBy(player) &&
                !ConsoleUIController.Instance.GetMenuDisplayed(pad))
                Open(player);
        }
    }
}
