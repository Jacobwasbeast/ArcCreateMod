using System.Collections.Generic;
using Arc;
using Arc.Api.BlockEntities;
using Arc.Api.Event.Lifecycle;
using Arc.Api.ItemGroups;
using Arc.Api.ObjectBuilder;
using Arc.Api.Registries;
using Arc.Api.Util;
using ArcCreate.Kinetics;
using ArcCreate.Relays;
using ConsolesForever.Blocks;
using ConsolesForever.Items;

namespace ArcCreate;

public sealed class CreateMod : IModInitializer
{
    internal const string Id = "create";
    private const float Hardness = 1.5f;
    private const float Resistance = 6.0f;

    internal static List<Item> Items { get; } = new();
    internal static BlockEntityType<RelayBlockEntity> RelayType { get; private set; }
    internal static BlockEntityType<GearboxBlockEntity> GearboxType { get; private set; }
    internal static Item VerticalGearbox { get; private set; }

    public void OnInitialize()
    {
        ShaftBlock shaft = AddBlock("shaft", SoundType.Stone, new ShaftBlock());
        AddItem("shaft", new KineticItem(shaft));
        CogwheelBlock cogwheel = AddBlock("cogwheel", SoundType.Wood, new CogwheelBlock(CogSize.Small));
        AddItem("cogwheel", new KineticItem(cogwheel));
        CogwheelBlock large = AddBlock("large_cogwheel", SoundType.Wood, new CogwheelBlock(CogSize.Large));
        Item largeItem = AddItem("large_cogwheel", new KineticItem(large));
        GearboxBlock gearbox = AddBlock("gearbox", SoundType.Wood, new GearboxBlock());
        AddItem("gearbox", new KineticItem(gearbox));
        VerticalGearbox = AddItem("vertical_gearbox", new VerticalGearboxItem(gearbox));
        RelayType = AddType("simple_kinetic", () => new RelayBlockEntity(), shaft, cogwheel, large);
        GearboxType = AddType("gearbox", () => new GearboxBlockEntity(), gearbox);
        ArcItemGroupBuilder.Create(new Identifier(Id, "base")).Icon(() => new ItemInstance(largeItem))
            .AppendItems(stacks =>
            {
                foreach (Item item in Items)
                    stacks.Add(new ItemInstance(item));
            }).Build();
        ServerBlockEntityEvents.BlockEntityUnload.Register((entity, world) =>
        {
            if (entity is KineticBlockEntity kinetic)
                kinetic.Unload();
        });
        ServerWorldEvents.Unload.Register((server, world) => KineticNetworks.Forget(world));
        ServerLifecycleEvents.ServerStopped.Register(server => KineticNetworks.Clear());
    }

    private static T AddBlock<T>(string name, SoundType sounds, T block) where T : Block
    {
        return Registry.Register(Registry.Blocks, Id + ":" + name,
            ArcBlockSettings.Of(block.Material).Strength(Hardness, Resistance).Sounds(sounds).NonOpaque().Apply(block));
    }

    private static Item AddItem(string name, Item item)
    {
        Items.Add(item);
        return Registry.Register(Registry.Items, Id + ":" + name, item);
    }

    private static BlockEntityType<T> AddType<T>(string name, BlockEntityType<T>.Factory create, params Block[] blocks)
        where T : KineticBlockEntity
    {
        return Registry.Register(Registry.BlockEntityTypes, Id + ":" + name,
            ArcBlockEntityTypeBuilder.Create(create, blocks).Build());
    }
}
