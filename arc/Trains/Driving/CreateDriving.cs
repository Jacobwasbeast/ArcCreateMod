using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcCreate.Contraptions.Movement;
using ConsolesForever.Blocks;
using ConsolesForever.Items;

namespace ArcCreate.Trains.Driving;

internal static class CreateDriving
{
    private const float Hardness = 3.0f;
    private const float Resistance = 6.0f;

    internal static void Register()
    {
        TrainControlsBlock controls = CreateRegistry.AddBlock("controls", new TrainControlsBlock(),
            ArcBlockSettings.Of(Material.Metal, MaterialColor.TerracottaBrown).Strength(Hardness, Resistance)
                .Sounds(SoundType.Metal).BreakByTool(ArcToolTags.Pickaxes).NonOpaque());
        CreateRegistry.AddItem("controls", new BlockItem(controls));
        BlockMovement.Register(controls, new TrainControlsMovement());
    }
}
