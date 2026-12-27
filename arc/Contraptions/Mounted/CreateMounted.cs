using Arc.Api.BlockEntities;
using Arc.Api.Entity;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcCreate.Carts;
using ArcCreate.Carts.Couplings;
using ArcCreate.Contraptions.Movement;
using ConsolesForever.Blocks;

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
        BlockMovement.Register(assembler, new CartAssemblerMovement());
    }
}
