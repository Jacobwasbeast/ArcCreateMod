using Arc.Api.BlockEntities;
using Arc.Api.Event.Player;
using ArcCreate.Contraptions.Storage;
using ArcCreate.Logistics.Chutes;
using ArcCreate.Logistics.Crates;
using ArcCreate.Logistics.Ejectors;
using ArcCreate.Logistics.Hatches;
using ConsolesForever.Blocks;
using ConsolesForever.Items;

namespace ArcCreate.Logistics;

internal static class CreateLogistics
{
    private const float EjectorImpact = 2.0f;

    internal static BlockEntityType<SmartChuteBlockEntity> SmartChuteType { get; private set; }
    internal static BlockEntityType<CreativeCrateBlockEntity> CreativeCrateType { get; private set; }
    internal static BlockEntityType<ItemHatchBlockEntity> ItemHatchType { get; private set; }

    internal static BlockEntityType<EjectorBlockEntity> EjectorType { get; private set; }

    internal static void Register()
    {
        EjectorBlock ejector = CreateRegistry.AddBlock("weighted_ejector", SoundType.Stone,
            new EjectorBlock { StressImpact = EjectorImpact });
        CreateRegistry.AddItem("weighted_ejector", new EjectorItem(ejector));
        EjectorType = CreateRegistry.AddType("weighted_ejector", () => new EjectorBlockEntity(), ejector);
        EjectorPackets.Register();
        UseBlockCallback.Event.Register(EjectorItem.Select);
        SmartChuteBlock chute = CreateRegistry.AddBlock("smart_chute", SoundType.NetheriteBlock, new SmartChuteBlock());
        CreateRegistry.AddItem("smart_chute", new BlockItem(chute));
        SmartChuteType = CreateRegistry.AddType("smart_chute", () => new SmartChuteBlockEntity(), chute);
        CreativeCrateBlock crate = CreateRegistry.AddBlock("creative_crate", SoundType.Stone, new CreativeCrateBlock());
        CreateRegistry.AddItem("creative_crate", new BlockItem(crate));
        CreativeCrateType = CreateRegistry.AddType("creative_crate", () => new CreativeCrateBlockEntity(), crate);
        ItemMount.Register(crate, new CrateMount());
        ItemHatchBlock hatch = CreateRegistry.AddBlock("item_hatch", SoundType.NetheriteBlock, new ItemHatchBlock());
        CreateRegistry.AddItem("item_hatch", new BlockItem(hatch));
        ItemHatchType = CreateRegistry.AddType("item_hatch", () => new ItemHatchBlockEntity(), hatch);
    }
}
