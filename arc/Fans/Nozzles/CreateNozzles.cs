using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ConsolesForever.Blocks;
using ConsolesForever.Items;

namespace ArcCreate.Fans.Nozzles;

internal static class CreateNozzles
{
    private const float Hardness = 1.5f;
    private const float Resistance = 6.0f;

    internal static BlockEntityType<NozzleBlockEntity> NozzleType { get; private set; }

    internal static void Register()
    {
        NozzleBlock nozzle = CreateRegistry.AddBlock("nozzle", new NozzleBlock(),
            ArcBlockSettings.Of(Material.Stone).Strength(Hardness, Resistance).Sounds(SoundType.Stone).NonOpaque()
                .BreakByTool(ArcToolTags.Pickaxes).BreakByTool(ArcToolTags.Axes).BreakByHand(false));
        CreateRegistry.AddItem("nozzle", new BlockItem(nozzle));
        NozzleType = CreateRegistry.AddType("nozzle", () => new NozzleBlockEntity(), nozzle);
    }
}
