using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.Particles;
using Arc.Api.Registries;
using Arc.Api.Tool;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Sounds;

namespace ArcCreate.Decoration.Bells;

internal static class CreateBells
{
    private const float Hardness = 3.0f;
    private const float Resistance = 6.0f;

    internal static PeculiarBellBlock Peculiar { get; private set; }
    internal static HauntedBellBlock Haunted { get; private set; }
    internal static BlockEntityType<PeculiarBellBlockEntity> PeculiarType { get; private set; }
    internal static BlockEntityType<HauntedBellBlockEntity> HauntedType { get; private set; }
    internal static BlockEntityType<DeskBellBlockEntity> DeskType { get; private set; }
    internal static SoundEvent HauntedSound { get; private set; }
    internal static SoundEvent ConvertSound { get; private set; }
    internal static SoundEvent DeskSound { get; private set; }
    internal static ParticleType Soul { get; private set; }
    internal static ParticleType SoulBase { get; private set; }

    internal static void Register()
    {
        HauntedSound = CreateRegistry.AddSound("haunted_bell_use");
        ConvertSound = CreateRegistry.AddSound("haunted_bell_convert");
        DeskSound = CreateRegistry.AddSound("desk_bell");
        Soul = Registry.Register(Registry.ParticleTypes, CreateMod.Id + ":soul", ArcParticleTypes.Simple());
        SoulBase = Registry.Register(Registry.ParticleTypes, CreateMod.Id + ":soul_base", ArcParticleTypes.Simple());
        Peculiar = Add("peculiar_bell", new PeculiarBellBlock(), MakeSettings(MaterialColor.Gold));
        Haunted = Add("haunted_bell", new HauntedBellBlock(), MakeSettings(MaterialColor.Sand));
        DeskBellBlock desk = Add("desk_bell", new DeskBellBlock(),
            ArcBlockSettings.Of(Material.Decoration, MaterialColor.Sand).BreakInstantly().Sounds(SoundType.Stone)
                .NonOpaque());
        PeculiarType = CreateRegistry.AddType("peculiar_bell", () => new PeculiarBellBlockEntity(), Peculiar);
        HauntedType = CreateRegistry.AddType("haunted_bell", () => new HauntedBellBlockEntity(), Haunted);
        DeskType = CreateRegistry.AddType("desk_bell", () => new DeskBellBlockEntity(), desk);
    }

    private static T Add<T>(string name, T block, ArcBlockSettings settings) where T : Block
    {
        CreateRegistry.AddBlock(name, block, settings);
        CreateRegistry.AddItem(name, new BlockItem(block));
        return block;
    }

    private static ArcBlockSettings MakeSettings(MaterialColor color)
    {
        return ArcBlockSettings.Of(Material.Metal, color).Strength(Hardness, Resistance).Sounds(SoundType.Anvil)
            .BreakByTool(ArcToolTags.Pickaxes).BreakByHand(false).NonOpaque();
    }
}
