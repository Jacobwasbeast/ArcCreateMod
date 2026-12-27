using Arc.Api.BlockEntities;
using Arc.Api.Event.Lifecycle;
using Arc.Api.ObjectBuilder;
using Arc.Api.Particles;
using Arc.Api.Registries;
using Arc.Api.Tool;
using ArcCreate.Packages.Packagers;
using ArcCreate.Stock.Links;
using ArcCreate.Stock.Networks;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Sounds;

namespace ArcCreate.Stock;

internal static class CreateStock
{
    private const float Hardness = 3.0f;
    private const float Resistance = 6.0f;

    internal static BlockEntityType<StockLinkBlockEntity> LinkType { get; private set; }
    internal static SoundEvent LinkSound { get; private set; }
    internal static ParticleType Waves { get; private set; }

    internal static void Register()
    {
        LinkSound = CreateRegistry.AddSound("stock_link");
        Waves = Registry.Register(Registry.ParticleTypes, CreateMod.Id + ":wifi", ArcParticleTypes.Simple());
        StockLinkBlock link = CreateRegistry.AddBlock("stock_link", new StockLinkBlock(),
            GetSettings(MaterialColor.TerracottaBlue, SoundType.NetheriteBlock));
        Item linkItem = CreateRegistry.AddItem("stock_link", new LinkedItem(link));
        LinkType = CreateRegistry.AddType("packager_link", () => new StockLinkBlockEntity(), link);
        PackagerBlock.LetAttach(linkItem);
        StockNetworks.Register();
        ServerBlockEntityEvents.BlockEntityUnload.Register((entity, world) =>
        {
            if (entity is StockLinkBlockEntity unloaded)
                unloaded.Forget();
        });
    }

    private static ArcBlockSettings GetSettings(MaterialColor colour, SoundType sounds)
    {
        return ArcBlockSettings.Of(Material.Metal, colour).Strength(Hardness, Resistance).Sounds(sounds)
            .BreakByTool(ArcToolTags.Pickaxes).NonOpaque();
    }
}
