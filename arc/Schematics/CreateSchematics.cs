using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.ScreenHandler;
using Arc.Api.Tool;
using Arc.Api.Util;
using ArcCreate.Schematics.Blueprints;
using ArcCreate.Schematics.Files;
using ArcCreate.Schematics.Printing;
using ArcCreate.Schematics.Requirements;
using ArcCreate.Schematics.Table;
using ConsolesForever.Blocks;
using ConsolesForever.Items;

namespace ArcCreate.Schematics;

internal static class CreateSchematics
{
    private const float TableHardness = 2.5f;

    internal static Item Empty { get; private set; }
    internal static Item Quill { get; private set; }
    internal static Item Schematic { get; private set; }

    internal static SchematicTableBlock Table { get; private set; }
    internal static BlockEntityType<SchematicTableBlockEntity> TableType { get; private set; }
    internal static ScreenHandlerType<SchematicTableMenu> TableMenuType { get; private set; }

    internal static void Register()
    {
        Empty = CreateRegistry.AddItem("empty_schematic", new Item());
        Quill = CreateRegistry.AddItem("schematic_and_quill", new QuillItem());
        Schematic = CreateRegistry.AddUnlistedItem("schematic", new SchematicItem());
        AddTable();
        CreateBlockData.Register();
        CreateBlockCosts.Register();
        GameBlockCosts.Register();
        SchematicPackets.Register();
        SchematicUploads.Register();
        ServerSchematics.Register();
    }

    private static void AddTable()
    {
        Table = CreateRegistry.AddBlock("schematic_table", new SchematicTableBlock(),
            ArcBlockSettings.Of(Material.Wood, MaterialColor.Podzol).Strength(TableHardness, TableHardness)
                .Sounds(SoundType.Wood).BreakByTool(ArcToolTags.Axes).BreakByTool(ArcToolTags.Pickaxes)
                .NonOpaque());
        TableType = CreateRegistry.AddType("schematic_table", () => new SchematicTableBlockEntity(), Table);
        CreateRegistry.AddItem("schematic_table", new BlockItem(Table));
        TableMenuType = ScreenHandlerRegistry.RegisterExtended(new Identifier(CreateMod.Id, "schematic_table"),
            (syncId, inventory, buffer) => SchematicTableMenu.Open(inventory, buffer));
    }
}
