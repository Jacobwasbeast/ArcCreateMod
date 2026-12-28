using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.ScreenHandler;
using Arc.Api.Tool;
using Arc.Api.Util;
using ArcCreate.Packages.Packagers;
using ConsolesForever.Blocks;
using ConsolesForever.Items;
using ConsolesForever.Sounds;

namespace ArcCreate.Packages.Ports;

internal static class CreatePorts
{
    private const string PostboxSuffix = "_postbox";
    private const float FrogportHardness = 3.0f;
    private const float FrogportResistance = 6.0f;
    private const float PostboxHardness = 2.0f;

    internal static BlockEntityType<FrogportBlockEntity> FrogportType { get; private set; }
    internal static BlockEntityType<PostboxBlockEntity> PostboxType { get; private set; }
    internal static Block WhitePostbox { get; private set; }
    internal static ScreenHandlerType<PortMenu> MenuType { get; private set; }
    internal static SoundEvent CloseSound { get; private set; }
    internal static SoundEvent CatchSound { get; private set; }

    internal static void Register()
    {
        CloseSound = CreateRegistry.AddSound("frogport_close");
        CatchSound = CreateRegistry.AddSound("frogport_catch");
        PortTargets.Add(ChainTarget.KindName, tag => new ChainTarget(tag));
        PortTargets.Add(StationTarget.KindName, tag => new StationTarget(tag));
        AddFrogport();
        AddPostboxes();
        MenuType = ScreenHandlerRegistry.RegisterExtended(new Identifier(CreateMod.Id, "package_port"),
            (syncId, inventory, buffer) => PortMenu.Open(inventory, buffer.ReadBlockPos()));
        PortPackets.Register();
    }

    private static void AddFrogport()
    {
        FrogportBlock block = CreateRegistry.AddBlock("package_frogport", new FrogportBlock(),
            ArcBlockSettings.Of(Material.Metal, MaterialColor.TerracottaBlue)
                .Strength(FrogportHardness, FrogportResistance).Sounds(SoundType.NetheriteBlock)
                .BreakByTool(ArcToolTags.Pickaxes).NonOpaque());
        PackagerBlock.LetAttach(CreateRegistry.AddItem("package_frogport", new BlockItem(block)));
        FrogportType = CreateRegistry.AddType("package_frogport", () => new FrogportBlockEntity(), block);
    }

    private static void AddPostboxes()
    {
        var blocks = new Block[DyeColor.ByBlockData.Length];
        foreach (DyeColor color in DyeColor.ByBlockData)
        {
            string name = color.GetJavaName() + PostboxSuffix;
            Block block = CreateRegistry.AddBlock(name, new PostboxBlock(),
                ArcBlockSettings.Of(Material.Wood, MaterialColor.GetDyeMaterial(color))
                    .Strength(PostboxHardness, PostboxHardness).Sounds(SoundType.Wood).BreakByTool(ArcToolTags.Axes)
                    .NonOpaque());
            blocks[color.BlockData] = block;
            if (color == DyeColor.White)
            {
                WhitePostbox = block;
                CreateRegistry.AddItem(name, new BlockItem(block));
            }
            else
            {
                CreateRegistry.AddUnlistedItem(name, new BlockItem(block));
            }
        }

        PostboxType = CreateRegistry.AddType("package_postbox", () => new PostboxBlockEntity(), blocks);
    }
}
