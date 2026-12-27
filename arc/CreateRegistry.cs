using System.Collections.Generic;
using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.Registries;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Items;
using ConsolesForever.Sounds;

namespace ArcCreate;

internal static class CreateRegistry
{
    private const float Hardness = 1.5f;
    private const float Resistance = 6.0f;

    private static readonly Dictionary<ulong, BlockEntityTypeBase> s_types = new();

    internal static List<Item> Items { get; } = new();
    internal static List<Item> BuildingItems { get; } = new();
    internal static List<Item> UnlistedItems { get; } = new();

    internal static T AddBlock<T>(string name, SoundType sounds, T block, float hardness = Hardness,
        float resistance = Resistance) where T : Block
    {
        return AddBlock(name, block,
            ArcBlockSettings.Of(block.Material).Strength(hardness, resistance).Sounds(sounds).NonOpaque());
    }

    internal static T AddBlock<T>(string name, T block, ArcBlockSettings settings) where T : Block
    {
        return Registry.Register(Registry.Blocks, CreateMod.Id + ":" + name, settings.Apply(block));
    }

    internal static Item AddItem(string name, Item item) => AddItem(name, item, Items);

    internal static Item AddBuildingItem(string name, Item item) => AddItem(name, item, BuildingItems);

    internal static Item AddUnlistedItem(string name, Item item) => AddItem(name, item, UnlistedItems);

    internal static SoundEvent AddSound(string name)
    {
        return Registry.Register(Registry.SoundEvents, CreateMod.Id + ":" + name,
            new SoundEvent(CreateMod.Id + ":" + name));
    }

    internal static BlockEntityType<T> AddType<T>(string name, BlockEntityType<T>.Factory create,
        params Block[] blocks) where T : BlockEntity
    {
        BlockEntityType<T> type = Registry.Register(Registry.BlockEntityTypes, CreateMod.Id + ":" + name,
            ArcBlockEntityTypeBuilder.Create(create, blocks).Build());
        s_types.Add(type.GetGameType(), type);
        return type;
    }

    internal static bool Fits(BlockEntity entity, Block block) => s_types[entity.GetType()].Supports(block);

    private static Item AddItem(string name, Item item, List<Item> shelf)
    {
        shelf.Add(item);
        return Registry.Register(Registry.Items, CreateMod.Id + ":" + name, item);
    }
}
