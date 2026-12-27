using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.Particles;
using Arc.Api.Registries;
using Arc.Api.Tool;
using ArcCreate.Contraptions.Movement;
using ArcCreate.Relays;
using ArcCreate.Steam.Whistles;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Sounds;
using static ArcCreate.CreateRegistry;

namespace ArcCreate.Steam;

internal static class CreateSteam
{
    internal const float EngineCapacity = 1024.0f;
    private const float ShaftHardness = 1.5f;
    private const float ShaftResistance = 6.0f;

    internal static SteamEngineBlock Engine { get; private set; }
    internal static BlockEntityType<SteamEngineBlockEntity> EngineType { get; private set; }
    internal static PoweredShaftBlock PoweredShaft { get; private set; }
    internal static BlockEntityType<PoweredShaftBlockEntity> PoweredShaftType { get; private set; }
    internal static WhistleBlock Whistle { get; private set; }
    internal static WhistleExtensionBlock WhistleExtension { get; private set; }
    internal static BlockEntityType<WhistleBlockEntity> WhistleType { get; private set; }
    internal static SoundEvent ChiffSound { get; private set; }
    internal static SoundEvent SteamSound { get; private set; }
    internal static ParticleType Jet { get; private set; }

    internal static void Register()
    {
        SteamSound = AddSound("steam");
        Jet = Registry.Register(Registry.ParticleTypes, CreateMod.Id + ":steam_jet", ArcParticleTypes.Simple());
        Engine = AddBlock("steam_engine", new SteamEngineBlock(), CreateRotation.Copper());
        AddItem("steam_engine", new BlockItem(Engine));
        EngineType = AddType("steam_engine", () => new SteamEngineBlockEntity(), Engine);
        ChiffSound = AddSound("chiff");
        WhistleSize.Small.Sound = AddSound("whistle_high");
        WhistleSize.Medium.Sound = AddSound("whistle");
        WhistleSize.Large.Sound = AddSound("whistle_low");
        Whistle = AddBlock("steam_whistle", new WhistleBlock(), CreateRotation.Copper());
        AddItem("steam_whistle", new BlockItem(Whistle));
        WhistleType = AddType("steam_whistle", () => new WhistleBlockEntity(), Whistle);
        WhistleExtension = AddBlock("steam_whistle_extension", new WhistleExtensionBlock(), CreateRotation.Copper());
        BlockMovement.Register(Whistle, new SupportedMovement(Whistle.GetTankSide));
        BlockMovement.Register(WhistleExtension, new SupportedMovement(state => Direction.Down));
        PoweredShaft = AddBlock("powered_shaft", new PoweredShaftBlock { StressCapacity = EngineCapacity },
            ArcBlockSettings.Of(Material.Stone).Strength(ShaftHardness, ShaftResistance).Sounds(SoundType.Stone)
                .NonOpaque().BreakByHand(false).BreakByTool(ArcToolTags.Pickaxes));
        PoweredShaftType = AddType("powered_shaft", () => new PoweredShaftBlockEntity(), PoweredShaft);
    }
}
