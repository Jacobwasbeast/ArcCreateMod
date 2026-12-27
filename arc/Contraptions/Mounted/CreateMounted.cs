using Arc.Api.BlockEntities;
using Arc.Api.Entity;
using Arc.Api.Event.Player;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcCreate.Carts;
using ArcCreate.Carts.Couplings;
using ArcCreate.Contraptions.Movement;
using ConsolesForever.Blocks;
using ConsolesForever.Entities.Vehicles;

namespace ArcCreate.Contraptions.Mounted;

internal static class CreateMounted
{
    private const float Hardness = 1.5f;
    private const float Resistance = 6.0f;

    internal static EntityType<CartContraptionEntity> EntityType { get; private set; }
    internal static BlockEntityType<CartAssemblerBlockEntity> AssemblerType { get; private set; }
    internal static CartAnchorBlock Anchor { get; private set; }

    internal static void Register()
    {
        CartHolds.Register();
        CreateCouplings.Register();
        ContraptionTypes.Register(CartContraption.Id, () => new CartContraption());
        EntityType = CreateContraptions.AddMover("contraption", level => new CartContraptionEntity(level));
        CartAssemblerBlock assembler = CreateRegistry.AddBlock("cart_assembler", new CartAssemblerBlock(),
            ArcBlockSettings.Of(Material.Stone, MaterialColor.ColorGrey).Strength(Hardness, Resistance)
                .Sounds(SoundType.Stone).NonOpaque().BreakByTool(ArcToolTags.Pickaxes)
                .BreakByTool(ArcToolTags.Axes));
        CreateRegistry.AddItem("cart_assembler", new CartAssemblerItem(assembler));
        AssemblerType = CreateRegistry.AddType("cart_assembler", () => new CartAssemblerBlockEntity(), assembler);
        Anchor = CreateRegistry.AddBlock("minecart_anchor", SoundType.Stone, new CartAnchorBlock());
        AddStructureItem("minecart_contraption", MinecartType.Rideable);
        AddStructureItem("furnace_minecart_contraption", MinecartType.Furnace);
        AddStructureItem("chest_minecart_contraption", MinecartType.Chest);
        UseEntityCallback.Event.Register(CartPickup.UseCart);
        BlockMovement.Register(assembler, new CartAssemblerMovement());
    }

    private static void AddStructureItem(string name, MinecartType type)
    {
        CartPickup.Add(type, CreateRegistry.AddUnlistedItem(name, new CartStructureItem(type)));
    }
}
