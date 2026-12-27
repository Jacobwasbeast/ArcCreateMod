using System.Collections.Generic;
using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcCreate.Kinetics;
using ArcCreate.Materials;
using ArcCreate.Relays.Encased;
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

    internal static List<Block> Relays { get; } = new();

    internal static void Register()
    {
        Relays.Add(CreateMod.Shaft);
        Relays.Add(CreateMod.Cogwheel);
        Relays.Add(CreateMod.LargeCogwheel);
        AddEncased("andesite", CreateMaterials.AndesiteCasing);
        AddEncased("brass", CreateMaterials.BrassCasing);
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

    private static void AddEncased(string metal, Block casing)
    {
        AddEncased(metal + "_encased_shaft", CreateMod.Shaft, casing, new EncasedShaftBlock(CreateMod.Shaft));
        AddEncased(metal + "_encased_cogwheel", CreateMod.Cogwheel, casing,
            new EncasedCogwheelBlock(CreateMod.Cogwheel));
        AddEncased(metal + "_encased_large_cogwheel", CreateMod.LargeCogwheel, casing,
            new EncasedCogwheelBlock(CreateMod.LargeCogwheel));
    }

    private static void AddEncased<T>(string name, Block bare, Block casing, T block) where T : KineticBlock, IEncased
    {
        Relays.Add(AddBlock(name, block, Stone()));
        Encasings.Add(bare, casing, block);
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
