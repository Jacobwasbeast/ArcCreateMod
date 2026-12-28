using System;
using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.Registries;
using Arc.Api.Tool;
using ArcCreate.Materials;
using ConsolesForever.Blocks;
using ConsolesForever.Items;
using ConsolesForever.Items.Combat;
using ConsolesForever.Items.Enchantments;
using GameItems = ConsolesForever.Items.Items;

namespace ArcCreate.Equipment.Backtanks;

internal static class CreateBacktanks
{
    private const float Impact = 4.0f;
    private const float CopperHardness = 3.0f;
    private const float CopperResistance = 6.0f;
    private const float NetheriteHardness = 50.0f;
    private const float NetheriteResistance = 1200.0f;

    internal static Enchantment Capacity { get; private set; }
    internal static BlockEntityType<BacktankBlockEntity> BacktankType { get; private set; }
    internal static BacktankItem Copper { get; private set; }
    internal static BacktankItem Netherite { get; private set; }

    internal static void Register()
    {
        Capacity = Registry.Register(Registry.Enchantments, CreateMod.Id + ":capacity", new CapacityEnchantment());
        Copper = Add("copper_backtank", EquipmentMaterials.Copper, () => CreateMaterials.CopperIngot,
            Of(MaterialColor.ColorOrange, CopperHardness, CopperResistance).Sounds(CreateSoundTypes.Copper));
        Netherite = Add("netherite_backtank", EquipmentMaterials.Netherite, () => GameItems.NetheriteIngot,
            Of(MaterialColor.ColorBlack, NetheriteHardness, NetheriteResistance).Sounds(SoundType.NetheriteBlock));
        Netherite.FireResistant();
        BacktankType = CreateRegistry.AddType("backtank", () => new BacktankBlockEntity(), Copper.Block,
            Netherite.Block);
    }

    private static ArcBlockSettings Of(MaterialColor color, float hardness, float resistance)
    {
        return ArcBlockSettings.Of(Material.Metal, color).Strength(hardness, resistance)
            .BreakByTool(ArcToolTags.Pickaxes).BreakByHand(false).NonOpaque();
    }

    private static BacktankItem Add(string name, ArmorMaterial material, Func<Item> repairedWith,
        ArcBlockSettings settings)
    {
        BacktankBlock block = CreateRegistry.AddBlock(name, new BacktankBlock { StressImpact = Impact }, settings);
        var item = new BacktankItem(material, repairedWith, block);
        CreateRegistry.AddItem(name, item);
        return item;
    }
}
