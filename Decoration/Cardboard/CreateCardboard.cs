using Arc.Api.Content;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ConsolesForever.Blocks;

namespace ArcCreate.Decoration.Cardboard;

internal static class CreateCardboard
{
    private const float Strength = 0.2f;
    private const int BurnTicks = 4000;
    private const int Ignition = 100;
    private const int Flammability = 20;

    internal static void Register()
    {
        CardboardBlock bare = Add("cardboard_block", new CardboardBlock());
        Add("bound_cardboard_block", new BoundCardboardBlock(bare));
    }

    private static CardboardBlock Add(string name, CardboardBlock block)
    {
        BuildingBlocks.Add(name, block, ArcBlockSettings.Of(Material.Wood, MaterialColor.ColorBrown)
            .Strength(Strength, Strength).Sounds(SoundType.Wood).BreakByTool(ArcToolTags.Axes));
        FuelRegistry.Instance.Add(block, BurnTicks);
        FlammableBlockRegistry.GetDefaultInstance().Add(block, Ignition, Flammability);
        return block;
    }
}
