using Arc.Api.Client.Screen;
using Arc.Api.Util;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Gui.Scenes.Menus;
using ConsolesForever.Sounds;
using ScreenButtons = Arc.Api.Client.Screen.Screens;

namespace ArcCreate.Ponder.Menus;

internal static class PonderScreens
{
    private const int BeforeControls = 2;

    private static ClientScreenType s_scene;
    private static ClientScreenType s_index;

    internal static int SceneId => s_scene.SceneId;
    internal static int IndexId => s_index.SceneId;

    internal static void Register()
    {
        s_scene = ClientScreenType.Register(new Identifier(CreateMod.Id, "ponder"),
            (pad, data, layer) => new PonderScene(pad, layer, (PonderRequest)data));
        s_index = ClientScreenType.Register(new Identifier(CreateMod.Id, "ponder_index"),
            (pad, data, layer) => new PonderIndexScene(pad, layer, (string)data));
        ScreenEvents.AfterInit.Register(AddButton);
        PonderKey.Register();
        PonderButton.Register();
    }

    internal static void Open(int pad, string item, int first = 0)
    {
        s_scene.Open(pad, new PonderRequest(item, first, false));
    }

    internal static void OpenFromIndex(int pad, string item) => s_scene.Open(pad, new PonderRequest(item, 0, true));

    internal static void OpenIndex(int pad, string item) => s_index.Open(pad, item);

    private static void AddButton(Minecraft game, UIScene screen, int width, int height)
    {
        if (screen is not HelpAndOptionsMenuScene || game.Level == null)
            return;
        ScreenButtons.AddButton(screen, new Identifier(CreateMod.Id, "ponder"), "arccreate.ponder.index", pad =>
        {
            ConsoleUIController.Instance.PlayUISFX(SoundEvents.UIPress);
            OpenIndex(pad, null);
        }, BeforeControls);
    }
}
