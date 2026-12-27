using ArcCreate.Rendering.Schematics;
using ArcCreate.Screens.Schematics;

namespace ArcCreate.Rendering;

internal static class SchematicRenderers
{
    internal static void Register()
    {
        SchematicScreens.Register();
        ClientSchematics.Register();
        QuillControls.Register();
        BlueprintControls.Register();
    }
}
