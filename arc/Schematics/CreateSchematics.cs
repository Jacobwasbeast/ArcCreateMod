using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.ScreenHandler;
using Arc.Api.Tool;
using Arc.Api.Util;
using ArcCreate.Schematics.Blueprints;
using ArcCreate.Equipment.Clipboards;
using ArcCreate.Schematics.Cannon;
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
    private const float CannonHardness = 3.5f;

    internal static Item Empty { get; private set; }
    internal static Item Quill { get; private set; }
    internal static Item Schematic { get; private set; }

    internal static SchematicTableBlock Table { get; private set; }
    internal static BlockEntityType<SchematicTableBlockEntity> TableType { get; private set; }
    internal static ScreenHandlerType<SchematicTableMenu> TableMenuType { get; private set; }

    internal static SchematicannonBlock Cannon { get; private set; }
    internal static BlockEntityType<SchematicannonBlockEntity> CannonType { get; private set; }
    internal static ScreenHandlerType<SchematicannonMenu> CannonMenuType { get; private set; }

    internal static void Register()
    {
        Empty = CreateRegistry.AddItem("empty_schematic", new Item());
        Quill = CreateRegistry.AddItem("schematic_and_quill", new QuillItem());
        Schematic = CreateRegistry.AddUnlistedItem("schematic", new SchematicItem());
        AddTable();
        AddCannon();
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

    private static void AddCannon()
    {
        Cannon = CreateRegistry.AddBlock("schematicannon", new SchematicannonBlock(),
            ArcBlockSettings.Of(Material.Stone, MaterialColor.ColorGrey).Strength(CannonHardness, CannonHardness)
                .Sounds(SoundType.Stone).BreakByTool(ArcToolTags.Pickaxes).BreakByHand(false).NonOpaque());
        CannonType = CreateRegistry.AddType("schematicannon", () => new SchematicannonBlockEntity(), Cannon);
        CreateRegistry.AddItem("schematicannon", new BlockItem(Cannon));
        CannonMenuType = ScreenHandlerRegistry.RegisterExtended(new Identifier(CreateMod.Id, "schematicannon"),
            (syncId, inventory, buffer) => SchematicannonMenu.Open(inventory, buffer));
        ChecklistPapers.Register(Items.Book, ChecklistBook.Write);
        ChecklistPapers.Register(Items.WrittenBook, ChecklistBook.Write);
        ChecklistPapers.Register(CreateClipboards.Clipboard, ChecklistClipboard.Write);
    }
}
