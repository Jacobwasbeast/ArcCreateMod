using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using Arc.Api.Client.Screen;
using ArcCreate.Rendering.Schematics;
using ArcCreate.Schematics;
using ArcCreate.Screens.Schematics;

namespace ArcCreate.Rendering;

internal static class SchematicRenderers
{
    internal static void Register(BlockEntityRendererRegistry renderers)
    {
        SchematicScreens.Register();
        SchematicSender.Register();
        ScreenRegistry.Register(CreateSchematics.TableMenuType,
            (handler, inventory, title) => new SchematicTableScreen(handler, inventory, title));
        ScreenRegistry.Register(CreateSchematics.CannonMenuType,
            (handler, inventory, title) => new SchematicannonScreen(handler, inventory, title));
        ModelLoadingRegistry.Register(SchematicannonRenderer.Load);
        renderers.Register(CreateSchematics.CannonType, dispatcher => new SchematicannonRenderer());
        ClientSchematics.Register();
        QuillControls.Register();
        BlueprintControls.Register();
    }
}
