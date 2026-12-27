using Arc.Api.Client.Screen;
using Arc.Api.Util;

namespace ArcCreate.Screens.Schematics;

internal static class SchematicScreens
{
    private static ClientScreenType s_prompt;
    private static ClientScreenType s_tools;
    private static ClientScreenType s_placement;

    internal static int PromptId => s_prompt.SceneId;
    internal static int ToolsId => s_tools.SceneId;
    internal static int PlacementId => s_placement.SceneId;

    internal static void Register()
    {
        s_prompt = ClientScreenType.Register(new Identifier(CreateMod.Id, "schematic_prompt"),
            (pad, data, layer) => new QuillScene(pad, layer));
        s_tools = ClientScreenType.Register(new Identifier(CreateMod.Id, "schematic_tools"),
            (pad, data, layer) => new ToolScene(pad, layer));
        s_placement = ClientScreenType.Register(new Identifier(CreateMod.Id, "schematic_placement"),
            (pad, data, layer) => new PlacementScene(pad, layer));
    }

    internal static void OpenPrompt(int pad) => s_prompt.Open(pad, null);

    internal static void OpenTools(int pad) => s_tools.Open(pad, null);

    internal static void OpenPlacement(int pad) => s_placement.Open(pad, null);
}
