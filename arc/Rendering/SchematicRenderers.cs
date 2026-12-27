using Arc.Api.Client.Screen;
using ArcCreate.Rendering.Schematics;
using ArcCreate.Schematics;
using ArcCreate.Screens.Schematics;

namespace ArcCreate.Rendering;

internal static class SchematicRenderers
{
    internal static void Register()
    {
        SchematicScreens.Register();
        SchematicSender.Register();
        ScreenRegistry.Register(CreateSchematics.TableMenuType,
            (handler, inventory, title) => new SchematicTableScreen(handler, inventory, title));
        ClientSchematics.Register();
        QuillControls.Register();
        BlueprintControls.Register();
    }
}
