using Arc.Api.BlockEntities;
using Arc.Api.Event.Lifecycle;
using Arc.Api.ObjectBuilder;
using Arc.Api.Particles;
using Arc.Api.Registries;
using Arc.Api.Tool;
using Arc.Api.Transfer;
using ArcCreate.Packages.Packagers;
using ArcCreate.Stock.Gauges;
using ArcCreate.Stock.Links;
using ArcCreate.Stock.Networks;
using ArcCreate.Stock.Requesters;
using ArcCreate.Stock.Shops;
using ArcCreate.Stock.Tickers;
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
    internal static BlockEntityType<TickerBlockEntity> TickerType { get; private set; }
    internal static BlockEntityType<RequesterBlockEntity> RequesterType { get; private set; }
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
        AddTicker();
        AddRequester();
        StockSounds.Register();
        CreateShops.Register();
        CreateGauges.Register();
        StockNetworks.Register();
        ServerBlockEntityEvents.BlockEntityUnload.Register((entity, world) =>
        {
            if (entity is StockLinkBlockEntity unloaded)
                unloaded.Forget();
        });
    }

    private static void AddTicker()
    {
        TickerBlock ticker = CreateRegistry.AddBlock("stock_ticker", new TickerBlock(),
            GetSettings(MaterialColor.Metal, SoundType.Glass).BreakByTool(ArcToolTags.Axes));
        CreateRegistry.AddItem("stock_ticker", new LinkedItem(ticker));
        TickerType = CreateRegistry.AddType("stock_ticker", () => new TickerBlockEntity(), ticker);
        ItemStorage.Sided.RegisterForBlockEntity(TickerType, (entity, side) => entity.Storage);
        TickerPackets.Register();
        StockKeepers.Register();
    }

    private static void AddRequester()
    {
        RequesterBlock requester = CreateRegistry.AddBlock("redstone_requester", new RequesterBlock(),
            GetSettings(MaterialColor.Stone, SoundType.NetheriteBlock));
        CreateRegistry.AddItem("redstone_requester", new RequesterItem(requester));
        RequesterType = CreateRegistry.AddType("redstone_requester", () => new RequesterBlockEntity(), requester);
        RequesterPackets.Register();
    }

    private static ArcBlockSettings GetSettings(MaterialColor colour, SoundType sounds)
    {
        return ArcBlockSettings.Of(Material.Metal, colour).Strength(Hardness, Resistance).Sounds(sounds)
            .BreakByTool(ArcToolTags.Pickaxes).NonOpaque();
    }
}
