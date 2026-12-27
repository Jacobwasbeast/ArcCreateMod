using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcCreate.Drills;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using static ArcCreate.CreateRegistry;

namespace ArcCreate;

internal static class CreateMachines
{
    private const float Hardness = 1.5f;
    private const float Resistance = 6.0f;
    private const float DrillImpact = 4.0f;

    internal static BlockEntityType<DrillBlockEntity> DrillType { get; private set; }

    internal static void Register()
    {
        DrillBlock drill = AddMachine("mechanical_drill", SoundType.Stone,
            new DrillBlock { StressImpact = DrillImpact });
        AddItem("mechanical_drill", new AlignedItem(drill));
        DrillType = AddType("drill", () => new DrillBlockEntity(), drill);
    }

    private static T AddMachine<T>(string name, SoundType sounds, T block, float hardness = Hardness) where T : Block
    {
        return AddBlock(name, block, ArcBlockSettings.Of(block.Material).Strength(hardness, Resistance).Sounds(sounds)
            .NonOpaque().BreakByTool(ArcToolTags.Pickaxes).BreakByTool(ArcToolTags.Axes).BreakByHand(false));
    }
}
