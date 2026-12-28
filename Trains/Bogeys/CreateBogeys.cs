using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcCreate.Contraptions.Movement;
using ConsolesForever.Blocks;

namespace ArcCreate.Trains.Bogeys;

internal static class CreateBogeys
{
    private const float Hardness = 3.0f;
    private const float Resistance = 6.0f;

    internal static BogeyBlock Small { get; private set; }
    internal static BogeyBlock Large { get; private set; }
    internal static BlockEntityType<BogeyBlockEntity> BogeyType { get; private set; }

    internal static void Register()
    {
        Small = CreateRegistry.AddBlock("small_bogey", new BogeyBlock(false), MakeSettings());
        Large = CreateRegistry.AddBlock("large_bogey", new BogeyBlock(true), MakeSettings());
        BogeyType = CreateRegistry.AddType("bogey", () => new BogeyBlockEntity(), Small, Large);
        var movement = new BogeyMovement();
        BlockMovement.Register(Small, movement);
        BlockMovement.Register(Large, movement);
    }

    private static ArcBlockSettings MakeSettings()
    {
        return ArcBlockSettings.Of(Material.Metal, MaterialColor.Podzol).Strength(Hardness, Resistance)
            .Sounds(SoundType.Metal).BreakByTool(ArcToolTags.Pickaxes).NonOpaque();
    }
}
