using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using static ArcCreate.CreateRegistry;

namespace ArcCreate.Relays;

internal static class CreateRotation
{
    private const float StoneHardness = 1.5f;
    private const float StoneResistance = 6.0f;

    internal static BlockEntityType<SplitShaftBlockEntity> SplitShaftType { get; private set; }
    internal static BlockEntityType<ChainDriveBlockEntity> ChainDriveType { get; private set; }
    internal static BlockEntityType<ChainGearshiftBlockEntity> ChainGearshiftType { get; private set; }

    internal static void Register()
    {
        SplitShaftBlock clutch = AddKinetic("clutch", new SplitShaftBlock(SplitShaftBlock.Released), Stone());
        SplitShaftBlock gearshift = AddKinetic("gearshift", new SplitShaftBlock(SplitShaftBlock.Reversed), Stone());
        SplitShaftType = AddType("split_shaft", () => new SplitShaftBlockEntity(), clutch, gearshift);
        ChainDriveBlock chainDrive = AddKinetic("encased_chain_drive", new ChainDriveBlock(), Stone());
        ChainDriveType = AddType("encased_chain_drive", () => new ChainDriveBlockEntity(), chainDrive);
        ChainGearshiftBlock chainGearshift =
            AddKinetic("adjustable_chain_gearshift", new ChainGearshiftBlock(), Stone());
        ChainGearshiftType = AddType("adjustable_chain_gearshift", () => new ChainGearshiftBlockEntity(),
            chainGearshift);
    }

    private static T AddKinetic<T>(string name, T block, ArcBlockSettings settings) where T : KineticBlock
    {
        AddBlock(name, block, settings);
        AddItem(name, new KineticItem(block));
        return block;
    }

    private static ArcBlockSettings Stone()
    {
        return ArcBlockSettings.Of(Material.Stone).Strength(StoneHardness, StoneResistance).Sounds(SoundType.Stone)
            .NonOpaque().BreakByTool(ArcToolTags.Pickaxes).BreakByTool(ArcToolTags.Axes).BreakByHand(false);
    }
}
