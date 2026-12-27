using System.Collections.Generic;
using Arc;
using Arc.Api.BlockEntities;
using Arc.Api.Event.Lifecycle;
using Arc.Api.Event.Player;
using Arc.Api.ItemGroups;
using Arc.Api.ObjectBuilder;
using Arc.Api.Particles;
using Arc.Api.Registries;
using Arc.Api.Util;
using ArcCreate.Belts;
using ArcCreate.Generators;
using ArcCreate.Kinetics;
using ArcCreate.Machines;
using ArcCreate.Materials;
using ArcCreate.Fans;
using ArcCreate.Processing;
using ArcCreate.Relays;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate;

public sealed class CreateMod : IModInitializer
{
    internal const string Id = "create";
    private const float Hardness = 1.5f;
    private const float Resistance = 6.0f;
    private const float BeltHardness = 0.8f;
    private const float CrankCapacity = 8.0f;
    private const float WaterWheelCapacity = 32.0f;
    private const float MotorCapacity = 16384.0f;
    private const float MillstoneImpact = 4.0f;
    private const float PressImpact = 8.0f;
    private const float MixerImpact = 4.0f;
    private const float FanImpact = 2.0f;

    internal static List<Item> Items { get; } = new();
    internal static BlockEntityType<RelayBlockEntity> RelayType { get; private set; }
    internal static BlockEntityType<GearboxBlockEntity> GearboxType { get; private set; }
    internal static BlockEntityType<HandCrankBlockEntity> HandCrankType { get; private set; }
    internal static BlockEntityType<CreativeMotorBlockEntity> CreativeMotorType { get; private set; }
    internal static BlockEntityType<WaterWheelBlockEntity> WaterWheelType { get; private set; }
    internal static BlockEntityType<MillstoneBlockEntity> MillstoneType { get; private set; }
    internal static BlockEntityType<PressBlockEntity> PressType { get; private set; }
    internal static BlockEntityType<MixerBlockEntity> MixerType { get; private set; }
    internal static BlockEntityType<BasinBlockEntity> BasinType { get; private set; }
    internal static BlockEntityType<FanBlockEntity> FanType { get; private set; }
    internal static BlockEntityType<BeltBlockEntity> BeltType { get; private set; }
    internal static ParticleType AirFlow { get; private set; }
    internal static Block AndesiteCasing { get; private set; }
    internal static ShaftBlock Shaft { get; private set; }
    internal static BeltBlock Belt { get; private set; }
    internal static Item AndesiteAlloy { get; private set; }
    internal static Item VerticalGearbox { get; private set; }
    internal static Item BeltConnector { get; private set; }

    public void OnInitialize()
    {
        AndesiteAlloy = AddItem("andesite_alloy", new Item());
        AndesiteCasing = AddBlock("andesite_casing", SoundType.Wood, new Block(Material.Wood));
        AddItem("andesite_casing", new BlockItem(AndesiteCasing));
        Shaft = AddBlock("shaft", SoundType.Stone, new ShaftBlock());
        AddItem("shaft", new KineticItem(Shaft));
        CogwheelBlock cogwheel = AddBlock("cogwheel", SoundType.Wood, new CogwheelBlock(CogSize.Small));
        AddItem("cogwheel", new KineticItem(cogwheel));
        CogwheelBlock large = AddBlock("large_cogwheel", SoundType.Wood, new CogwheelBlock(CogSize.Large));
        AddItem("large_cogwheel", new KineticItem(large));
        GearboxBlock gearbox = AddBlock("gearbox", SoundType.Wood, new GearboxBlock());
        AddItem("gearbox", new KineticItem(gearbox));
        VerticalGearbox = AddItem("vertical_gearbox", new VerticalGearboxItem(gearbox));
        HandCrankBlock crank = AddBlock("hand_crank", SoundType.Wood,
            new HandCrankBlock { StressCapacity = CrankCapacity });
        AddItem("hand_crank", new KineticItem(crank));
        WaterWheelBlock wheel = AddBlock("water_wheel", SoundType.Wood,
            new WaterWheelBlock { StressCapacity = WaterWheelCapacity });
        Item wheelItem = AddItem("water_wheel", new KineticItem(wheel));
        CreativeMotorBlock motor = AddBlock("creative_motor", SoundType.Stone,
            new CreativeMotorBlock { StressCapacity = MotorCapacity });
        AddItem("creative_motor", new KineticItem(motor));
        MillstoneBlock millstone = AddBlock("millstone", SoundType.Stone,
            new MillstoneBlock { StressImpact = MillstoneImpact });
        AddItem("millstone", new KineticItem(millstone));
        PressBlock press = AddBlock("mechanical_press", SoundType.Stone, new PressBlock { StressImpact = PressImpact });
        AddItem("mechanical_press", new ProcessorItem(press));
        MixerBlock mixer = AddBlock("mechanical_mixer", SoundType.Stone, new MixerBlock { StressImpact = MixerImpact });
        AddItem("mechanical_mixer", new ProcessorItem(mixer));
        BasinBlock basin = AddBlock("basin", SoundType.Metal, new BasinBlock());
        AddItem("basin", new BlockItem(basin));
        AddItem("whisk", new Item());
        FanBlock fan = AddBlock("encased_fan", SoundType.Stone, new FanBlock { StressImpact = FanImpact });
        AddItem("encased_fan", new KineticItem(fan));
        AddItem("propeller", new Item());
        Belt = AddBlock("belt", SoundType.Cloth, new BeltBlock(), BeltHardness, BeltHardness);
        BeltConnector = AddItem("belt_connector", new BeltConnectorItem());
        AddItem("iron_sheet", new Item());
        AddItem("golden_sheet", new Item());
        AddItem("wheat_flour", new Item());
        AddItem("dough", new Item());
        RelayType = AddType("simple_kinetic", () => new RelayBlockEntity(), Shaft, cogwheel, large);
        GearboxType = AddType("gearbox", () => new GearboxBlockEntity(), gearbox);
        HandCrankType = AddType("hand_crank", () => new HandCrankBlockEntity(), crank);
        WaterWheelType = AddType("water_wheel", () => new WaterWheelBlockEntity(), wheel);
        CreativeMotorType = AddType("motor", () => new CreativeMotorBlockEntity(), motor);
        MillstoneType = AddType("millstone", () => new MillstoneBlockEntity(), millstone);
        PressType = AddType("mechanical_press", () => new PressBlockEntity(), press);
        MixerType = AddType("mechanical_mixer", () => new MixerBlockEntity(), mixer);
        BasinType = AddType("basin", () => new BasinBlockEntity(), basin);
        FanType = AddType("encased_fan", () => new FanBlockEntity(), fan);
        BeltType = AddType("belt", () => new BeltBlockEntity(), Belt);
        AirFlow = Registry.Register(Registry.ParticleTypes, Id + ":air_flow", ArcParticleTypes.WithData(3));
        DroppedItemAir.Register();
        ProcessingRecipes.Register();
        ArcItemGroupBuilder.Create(new Identifier(Id, "base")).Icon(() => new ItemInstance(wheelItem))
            .AppendItems(stacks =>
            {
                foreach (Item item in Items)
                    stacks.Add(new ItemInstance(item));
            }).Build();
        UseBlockCallback.Event.Register(CasingApplication.Use);
        ServerBlockEntityEvents.BlockEntityUnload.Register((entity, world) =>
        {
            if (entity is KineticBlockEntity kinetic)
                kinetic.Unload();
        });
        ServerWorldEvents.Unload.Register((server, world) => KineticNetworks.Forget(world));
        ServerLifecycleEvents.ServerStopped.Register(server => KineticNetworks.Clear());
    }

    private static T AddBlock<T>(string name, SoundType sounds, T block, float hardness = Hardness,
        float resistance = Resistance) where T : Block
    {
        return Registry.Register(Registry.Blocks, Id + ":" + name,
            ArcBlockSettings.Of(block.Material).Strength(hardness, resistance).Sounds(sounds).NonOpaque().Apply(block));
    }

    private static Item AddItem(string name, Item item)
    {
        Items.Add(item);
        return Registry.Register(Registry.Items, Id + ":" + name, item);
    }

    private static BlockEntityType<T> AddType<T>(string name, BlockEntityType<T>.Factory create, params Block[] blocks)
        where T : BlockEntity
    {
        return Registry.Register(Registry.BlockEntityTypes, Id + ":" + name,
            ArcBlockEntityTypeBuilder.Create(create, blocks).Build());
    }
}
