using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.Recipes;
using Arc.Api.ScreenHandler;
using Arc.Api.Tool;
using Arc.Api.Util;
using ArcCreate.Contraptions.Storage;
using ConsolesForever.Blocks;
using ConsolesForever.Items;

namespace ArcCreate.Equipment.Toolboxes;

internal static class CreateToolboxes
{
    private const string Suffix = "_toolbox";
    private const float Hardness = 2.0f;

    private static readonly ToolboxBlock[] s_blocks = new ToolboxBlock[DyeColor.ByBlockData.Length];

    private static readonly ItemInstance[] s_icons = new ItemInstance[DyeColor.ByBlockData.Length];

    internal static BlockEntityType<ToolboxBlockEntity> ToolboxType { get; private set; }
    internal static ScreenHandlerType<ToolboxMenu> MenuType { get; private set; }
    internal static ItemInstance BrownToolbox => s_icons[DyeColor.Brown.BlockData];

    internal static void Register()
    {
        var mount = new ToolboxMount();
        foreach (DyeColor color in DyeColor.ByBlockData)
        {
            string name = color.GetJavaName() + Suffix;
            var block = new ToolboxBlock(color);
            CreateRegistry.AddBlock(name, block,
                ArcBlockSettings.Of(Material.Wood, MaterialColor.GetDyeMaterial(color)).Strength(Hardness, Hardness)
                    .Sounds(SoundType.Wood).BreakByTool(ArcToolTags.Axes).NonOpaque());
            s_blocks[color.BlockData] = block;
            ItemMount.Register(block, mount);
            var item = new ToolboxItem(block);
            if (color == DyeColor.Brown)
                CreateRegistry.AddItem(name, item);
            else
                CreateRegistry.AddUnlistedItem(name, item);
            s_icons[color.BlockData] = new ItemInstance(block);
        }

        ToolboxType = CreateRegistry.AddType("toolbox", () => new ToolboxBlockEntity(), s_blocks);
        MenuType = ScreenHandlerRegistry.RegisterExtended(new Identifier(CreateMod.Id, "toolbox"),
            (syncId, inventory, buffer) => ToolboxMenu.Open(inventory, buffer.ReadBlockPos()));
        CraftingRecipeTypeRegistry.Register(new Identifier(CreateMod.Id, "toolbox_dyeing"),
            json => new ToolboxDyeing());
        Toolbelts.Register();
        ToolboxChannel.Register();
    }

    internal static ItemInstance GetIcon(ToolboxBlock block)
    {
        return block == null ? ItemInstance.Empty : s_icons[block.Color.BlockData];
    }

    internal static ToolboxBlock Find(DyeColor color) => s_blocks[color.BlockData];
}
