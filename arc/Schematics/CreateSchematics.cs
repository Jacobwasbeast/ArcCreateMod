using ArcCreate.Schematics.Blueprints;
using ArcCreate.Schematics.Files;
using ArcCreate.Schematics.Printing;
using ArcCreate.Schematics.Requirements;
using ConsolesForever.Items;

namespace ArcCreate.Schematics;

internal static class CreateSchematics
{
    internal static Item Empty { get; private set; }
    internal static Item Quill { get; private set; }
    internal static Item Schematic { get; private set; }

    internal static void Register()
    {
        Empty = CreateRegistry.AddItem("empty_schematic", new Item());
        Quill = CreateRegistry.AddItem("schematic_and_quill", new QuillItem());
        Schematic = CreateRegistry.AddUnlistedItem("schematic", new SchematicItem());
        CreateBlockData.Register();
        CreateBlockCosts.Register();
        GameBlockCosts.Register();
        SchematicPackets.Register();
        ServerSchematics.Register();
    }
}
