using Arc.Api.BlockEntities;
using Arc.Api.Event.Player;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcCreate.Packages.Packagers;
using ArcCreate.Redstone.DisplayLinks;
using ConsolesForever.Blocks;
using ConsolesForever.Items;

namespace ArcCreate.Stock.Gauges;

internal static class CreateGauges
{
    private const float Hardness = 3.0f;
    private const float Resistance = 6.0f;

    internal static BlockEntityType<FactoryGaugeBlockEntity> GaugeType { get; private set; }

    internal static void Register()
    {
        FactoryGaugeBlock gauge = CreateRegistry.AddBlock("factory_gauge", new FactoryGaugeBlock(),
            ArcBlockSettings.Of(Material.Metal, MaterialColor.ColorOrange).Strength(Hardness, Resistance)
                .Sounds(SoundType.Metal).BreakByTool(ArcToolTags.Pickaxes).NonOpaque());
        Item item = CreateRegistry.AddItem("factory_gauge", new FactoryGaugeItem(gauge));
        GaugeType = CreateRegistry.AddType("factory_panel", () => new FactoryGaugeBlockEntity(), gauge);
        PackagerBlock.LetAttach(item);
        DisplaySources.Add(GaugeType.GetGameType(), new GaugeStatusSource());
        PlayerBlockBreakEvents.Before.Register(FactoryGaugeBlock.BreakPanel);
        GaugePackets.Register();
    }
}
