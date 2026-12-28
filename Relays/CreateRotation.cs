using System.Collections.Generic;
using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcCreate.Brackets;
using ArcCreate.ChainConveyors;
using ArcCreate.Contraptions.Movement;
using ArcCreate.Flywheels;
using ArcCreate.Gauges;
using ArcCreate.Generators;
using ArcCreate.Generators.Valves;
using ArcCreate.Generators.Wheels;
using ArcCreate.Kinetics;
using ArcCreate.Materials;
using ArcCreate.Regulators;
using ArcCreate.Relays.Encased;
using ArcCreate.Sequencing;
using ArcCreate.Turntables;
using ConsolesForever.Blocks;
using ConsolesForever.Items;
using static ArcCreate.CreateRegistry;

namespace ArcCreate.Relays;

internal static class CreateRotation
{
    private const float StoneHardness = 1.5f;
    private const float StoneResistance = 6.0f;
    private const float WoodHardness = 2.0f;
    private const float MetalHardness = 3.0f;
    private const float MetalResistance = 6.0f;
    private const float ValveHandleCapacity = 8.0f;
    private const float LargeWheelCapacity = 128.0f;
    private const float TurntableImpact = 4.0f;
    private const float ChainConveyorImpact = 1.0f;

    internal static BlockEntityType<SplitShaftBlockEntity> SplitShaftType { get; private set; }
    internal static BlockEntityType<SequencedGearshiftBlockEntity> SequencerType { get; private set; }
    internal static BlockEntityType<ChainDriveBlockEntity> ChainDriveType { get; private set; }
    internal static BlockEntityType<ChainGearshiftBlockEntity> ChainGearshiftType { get; private set; }
    internal static BlockEntityType<ChainConveyorBlockEntity> ChainConveyorType { get; private set; }
    internal static ChainConveyorBlock ChainConveyor { get; private set; }

    internal static BlockEntityType<SpeedControllerBlockEntity> SpeedControllerType { get; private set; }
    internal static BlockEntityType<SpeedometerBlockEntity> SpeedometerType { get; private set; }
    internal static BlockEntityType<StressometerBlockEntity> StressometerType { get; private set; }
    internal static BlockEntityType<FlywheelBlockEntity> FlywheelType { get; private set; }
    internal static BlockEntityType<TurntableBlockEntity> TurntableType { get; private set; }

    internal static LargeWaterWheelBlock LargeWaterWheel { get; private set; }
    internal static WheelStructureBlock WheelStructure { get; private set; }
    internal static BlockEntityType<LargeWaterWheelBlockEntity> LargeWaterWheelType { get; private set; }

    internal static ValveHandleBlock[] ValveHandles { get; private set; }
    internal static BlockEntityType<ValveHandleBlockEntity> ValveHandleType { get; private set; }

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
        SequencedGearshiftBlock sequencer = AddKinetic("sequenced_gearshift", new SequencedGearshiftBlock(), Stone());
        SequencerType = AddType("sequenced_gearshift", () => new SequencedGearshiftBlockEntity(), sequencer);
        ChainDriveBlock chainDrive = AddKinetic("encased_chain_drive", new ChainDriveBlock(), Stone());
        ChainDriveType = AddType("encased_chain_drive", () => new ChainDriveBlockEntity(), chainDrive);
        ChainGearshiftBlock chainGearshift =
            AddKinetic("adjustable_chain_gearshift", new ChainGearshiftBlock(), Stone());
        ChainGearshiftType = AddType("adjustable_chain_gearshift", () => new ChainGearshiftBlockEntity(),
            chainGearshift);
        ChainConveyor =
            AddKinetic("chain_conveyor", new ChainConveyorBlock { StressImpact = ChainConveyorImpact }, Stone());
        ChainConveyorType = AddType("chain_conveyor", () => new ChainConveyorBlockEntity(), ChainConveyor);
        RegisterBrackets();
        RegisterGenerators();
        RegisterRegulators();
        FlywheelBlock flywheel = AddKinetic("flywheel", new FlywheelBlock(), Metal());
        FlywheelType = AddType("flywheel", () => new FlywheelBlockEntity(), flywheel);
        TurntableBlock turntable =
            AddKinetic("turntable", new TurntableBlock { StressImpact = TurntableImpact }, Wood());
        TurntableType = AddType("turntable", () => new TurntableBlockEntity(), turntable);
    }

    private static void RegisterBrackets()
    {
        AddBracket("wooden_bracket", Material.Wood,
            ForPickaxeAndAxe(ArcBlockSettings.Of(Material.Wood).Sounds(SoundType.Scaffolding)));
        AddBracket("metal_bracket", Material.Metal,
            ArcBlockSettings.Of(Material.Metal).Sounds(SoundType.NetheriteBlock).NonOpaque()
                .BreakByTool(ArcToolTags.Pickaxes));
    }

    private static void AddBracket(string name, Material material, ArcBlockSettings settings)
    {
        AddItem(name, new BracketItem(AddBlock(name, new BracketBlock(material), settings)));
    }

    private static void RegisterGenerators()
    {
        LargeWaterWheel = AddBlock("large_water_wheel",
            new LargeWaterWheelBlock { StressCapacity = LargeWheelCapacity }, Wood());
        AddItem("large_water_wheel", new LargeWheelItem(LargeWaterWheel));
        WheelStructure = AddBlock("water_wheel_structure", new WheelStructureBlock(), Wood());
        LargeWaterWheelType =
            AddType("large_water_wheel", () => new LargeWaterWheelBlockEntity(), LargeWaterWheel);
        ValveHandles = new ValveHandleBlock[DyeColor.ByBlockData.Length + 1];
        for (int i = 0; i < ValveHandles.Length; i++)
        {
            var handle = new ValveHandleBlock(i == 0 ? null : DyeColor.ByBlockData[i - 1])
            {
                StressCapacity = ValveHandleCapacity
            };
            ValveHandles[i] = AddKinetic(handle.Name, handle, Copper());
            BlockMovement.Register(handle, HandleBlock.Movement);
        }

        ValveHandleType = AddType("valve_handle", () => new ValveHandleBlockEntity(), ValveHandles);
    }

    private static void RegisterRegulators()
    {
        SpeedControllerBlock controller =
            AddKinetic("rotation_speed_controller", new SpeedControllerBlock(), Metal());
        SpeedControllerType = AddType("rotation_speed_controller", () => new SpeedControllerBlockEntity(), controller);
        GaugeBlock speedometer =
            AddKinetic("speedometer", new GaugeBlock(() => SpeedometerType.Instantiate()), Wood());
        SpeedometerType = AddType("speedometer", () => new SpeedometerBlockEntity(), speedometer);
        GaugeBlock stressometer =
            AddKinetic("stressometer", new GaugeBlock(() => StressometerType.Instantiate()), Wood());
        StressometerType = AddType("stressometer", () => new StressometerBlockEntity(), stressometer);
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
        return ForPickaxeAndAxe(ArcBlockSettings.Of(Material.Stone).Strength(StoneHardness, StoneResistance)
            .Sounds(SoundType.Stone)).BreakByHand(false);
    }

    private static ArcBlockSettings Wood()
    {
        return ForPickaxeAndAxe(ArcBlockSettings.Of(Material.Wood).Strength(WoodHardness).Sounds(SoundType.Wood));
    }

    private static ArcBlockSettings Metal()
    {
        return ForPickaxeAndAxe(ArcBlockSettings.Of(Material.Metal).Strength(MetalHardness, MetalResistance)
            .Sounds(SoundType.Metal)).BreakByHand(false);
    }

    internal static ArcBlockSettings Copper()
    {
        return ArcBlockSettings.Of(Material.Metal).Strength(MetalHardness, MetalResistance).Sounds(SoundType.Metal)
            .NonOpaque().BreakByHand(false).BreakByTool(ArcToolTags.Pickaxes);
    }

    private static ArcBlockSettings ForPickaxeAndAxe(ArcBlockSettings settings)
    {
        return settings.NonOpaque().BreakByTool(ArcToolTags.Pickaxes).BreakByTool(ArcToolTags.Axes);
    }
}
